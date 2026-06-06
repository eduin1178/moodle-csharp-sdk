<?php
/**
 * Inicializa los Web Services REST de Moodle para pruebas de integración.
 *
 * Qué hace (idempotente — se puede re-ejecutar sin duplicar):
 *   1. Activa web services y el protocolo REST.
 *   2. Crea un servicio externo "integration_api".
 *   3. Le agrega funciones (site info + listado de usuarios).
 *   4. Genera (o reutiliza) un token permanente para el usuario admin.
 *
 * Uso (desde la carpeta del proyecto, contenedores arriba):
 *   docker compose exec -T -u daemon moodle php < scripts/init-webservices.php
 *
 * IMPORTANTE: usar SIEMPRE "-u daemon". Si se ejecuta como root (el usuario por
 * defecto de 'docker compose exec'), el CLI escribe archivos de caché en
 * /bitnami/moodledata con dueño root, y luego Apache (que corre como 'daemon')
 * no puede escribir en ellos → error "invaliddatarootpermissions" en las
 * llamadas a web services. Si ya ocurrió, restaura el dueño con:
 *   docker compose exec moodle chown -R daemon:daemon /bitnami/moodledata
 */

define('CLI_SCRIPT', true);
require('/opt/bitnami/moodle/config.php');
require_once($CFG->libdir . '/externallib.php');
require_once($CFG->dirroot . '/webservice/lib.php');

global $DB;

// --- 1. Activar web services + REST ---
set_config('enablewebservices', 1);
set_config('webserviceprotocols', 'rest');

// --- 2. Crear u obtener el servicio externo ---
$shortname = 'integration_api';
$service = $DB->get_record('external_services', ['shortname' => $shortname]);
if (!$service) {
    $service = new stdClass();
    $service->name = 'Integration API';
    $service->shortname = $shortname;
    $service->enabled = 1;
    $service->restrictedusers = 0;
    $service->downloadfiles = 1;
    $service->uploadfiles = 1;
    $service->timecreated = time();
    $service->timemodified = time();
    $service->id = $DB->insert_record('external_services', $service);
    echo "Servicio creado: {$shortname} (id={$service->id})\n";
} else {
    echo "Servicio ya existe: {$shortname} (id={$service->id})\n";
}

// --- 3. Agregar funciones al servicio ---
$functions = [
    'core_webservice_get_site_info',     // smoke test, sin parámetros
    'core_user_get_users',               // listado de usuarios por criterio
    'core_user_get_users_by_field',      // búsqueda por campo (id, email, etc.)
    'core_enrol_get_users_courses',      // cursos de un usuario
    'core_enrol_get_enrolled_users',     // usuarios matriculados en un curso
    'core_course_get_contents',          // secciones y actividades de un curso
    'gradereport_user_get_grade_items',  // calificaciones (nota ya calculada)
    'mod_assign_get_assignments',        // tareas de un curso (extensión futura)
];
foreach ($functions as $fname) {
    $exists = $DB->record_exists('external_services_functions', [
        'externalserviceid' => $service->id,
        'functionname' => $fname,
    ]);
    if (!$exists) {
        $rec = new stdClass();
        $rec->externalserviceid = $service->id;
        $rec->functionname = $fname;
        $DB->insert_record('external_services_functions', $rec);
        echo "  + funcion agregada: {$fname}\n";
    } else {
        echo "  = funcion ya estaba: {$fname}\n";
    }
}

// --- 4. Generar (o reutilizar) token para el admin ---
$admin = get_admin();
$existing = $DB->get_record('external_tokens', [
    'externalserviceid' => $service->id,
    'userid' => $admin->id,
    'tokentype' => EXTERNAL_TOKEN_PERMANENT,
]);
if ($existing) {
    $token = $existing->token;
    echo "\nToken existente reutilizado.\n";
} else {
    $token = external_generate_token(
        EXTERNAL_TOKEN_PERMANENT,
        $service->id,
        $admin->id,
        context_system::instance()
    );
    echo "\nToken nuevo generado.\n";
}

// --- 5. Purgar cachés (Moodle cachea las descripciones de WS) ---
purge_all_caches();
echo "\nCachés purgadas.\n";

echo "\n=================================================\n";
echo "TOKEN    : {$token}\n";
echo "USUARIO  : {$admin->username} (id={$admin->id})\n";
echo "SERVICIO : {$shortname}\n";
echo "=================================================\n";
