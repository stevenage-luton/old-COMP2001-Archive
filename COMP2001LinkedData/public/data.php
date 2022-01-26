<?php

include_once '../src/model/DataAccess.php';
include_once '../src/model/depression.php';



if(!isset($db)) {
    $db = new DataAccess();
}

?>
<head>
    <link rel="stylesheet" href="../assets/style.php"/>
    <!-- Make sure you put this AFTER Leaflet's CSS -->
    <script src="https://unpkg.com/leaflet@1.3.4/dist/leaflet.js"
            integrity="sha512-nMMmRyTVoLYqjP9hrbed9S+FzjZHW5gY1TWCHA5ckwXZBadntCNs8kEqAWdrb9O7rxbCaA4lKTIWjDXZxflOcA=="
            crossorigin=""></script>
    <meta name="viewport" content="width=device-width, initial-scale=1">
</head>

<body>
<div class="navbar">
    <a href="index.php">Home</a>
    <a class="active" href="data.php">Data</a>
    <a href="../depression/index.php">JSON-LD</a>
</div>

<div class="text_container">
    <h1>North East & West Devon NHS CCG data</h1>
    <p>This data is displayed from the csv data set provided from the Plymouth OpenData repository
        found here:   <a href="https://plymouth.thedata.place/dataset/depression-plymouth">
            https://plymouth.thedata.place/dataset/depression-plymouth</a></p>

        <div class="row">
            <div class="center_table">
                <table class="table table-striped table-bordered border-success">
                    <thead class="bg-success text-white">
                    <tr>
                        <th>Depression</th>
                        <th>Average of Total Doctors</th>
                        <th>Average of HCPs</th>
                        <th>Average of Nurses</th>
                        <th>Average of Grand Total</th>
                        <th>Count People</th>
                    </tr>
                    </thead>
                    <tbody class="border-success">
                    <?php

                    $HTML = "";
                    $depression = $db->Depression();
                    if($depression)
                    {
                        foreach($depression as $line)
                        {
                            $HTML .= "<tr>";
                            $HTML .= "<td>".$line->depression()."</td>";
                            $HTML .= "<td>".$line->avgTotalDoc()."</td>";
                            $HTML .= "<td>".$line->avgTotalHcp()."</td>";
                            $HTML .= "<td>".$line->avgNurse()."</td>";
                            $HTML .= "<td>".$line->avgGrandTotal()."</td>";
                            $HTML .= "<td>".$line->countPeople()."</td>";
                            $HTML .= "</tr>";
                        }
                    }
                    echo $HTML;


                    ?>

                    </tbody>
                </table>
            </div>
    </div>
</div>
</body>

<?php include_once 'footer.php'; ?>