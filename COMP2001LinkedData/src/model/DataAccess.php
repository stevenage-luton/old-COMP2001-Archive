<?php

include_once 'depression.php';

Class DataAccess{

    public function Depression(){

        $entries = [];
        $headers = [];

        $file = fopen('../assets/data/PlymouthDepression.csv','r');

        if($file){

            $lineCount = 0;


            while ($data = fgetcsv($file, 1000, ",")){

                if ($lineCount > 0){

                    $newEntry = new depression($data[0], $data[1], $data[2], $data[3], $data[4], $data[5] );
                    $entries[] = $newEntry;
                    $lineCount++;
                }else{
                    $headers = $data;
                    $lineCount++;
                }

            }


        }

        return $entries;
    }


}
