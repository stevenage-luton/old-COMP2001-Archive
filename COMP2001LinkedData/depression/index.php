<?php

header("Access-Control-Allow-Origin: *");
header("Content-Type: application/json; charset-UTF-8");

include_once '../src/model/DataAccess.php';
include_once '../src/model/depression.php';

if (!isset($db)){
    $db = new DataAccess();
}

$depression = $db->Depression();

if ($depression){
    $code = 200;
    header_remove();
    http_response_code($code);
    header('Content-Type: application/json');
    header('Status: '.$code);

    echo getSemanticMarkup($depression);
}else{
    http_response_code(404);

    echo json_encode(array("message" => "no data found."));

}

function getSemanticMarkup($response){
    $semanticResult = '{ "@context" : { "Place" : "http://www.schema.org", "depression" : "http://web.socem.plymouth.ac.uk" }, "Place": [ ';

    foreach ($response as $depression){
        $semanticResult .= '
        {   "@type" : "Place",
            "depression" : "'.$depression->depression().'",
            "avgTotalDoc" : "'.$depression->avgTotalDoc().'",
            "avgTotalHcp" : "'.$depression->avgTotalHcp().'",
            "avgNurse" : "'.$depression->avgNurse().'",
            "avgGrandTotal" : "'.$depression->avgGrandTotal().'",
            "countPeople" : "'.$depression->countPeople().'"
        },';
    }

    $semanticResult = substr($semanticResult,0,-1);
    $semanticResult .= ']}';

    return $semanticResult;
}

function returnJSON($response, $code){
    header_remove();
    http_response_code($code);
    header('Content-Type: application/json');
    header('Status: '.$code);

    return  json_encode(array('status' => $code, 'message' => $response));
}