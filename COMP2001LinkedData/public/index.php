<?php

?>

<html>
<head>
    <link rel="stylesheet" href="../assets/style.php"/>
    <meta name="viewport" content="width=device-width, initial-scale=1">
</head>

<body>

    <div class="navbar">
        <a class="active" href="index.php">Home</a>
        <a href="data.php">Data</a>
        <a href="../depression/index.php">JSON-LD</a>
    </div>

        <div class = "text_container">
            <h1>Welcome</h1>
            <p>This semantic web application uses and displays data from the North East & West Devon Clinical Commissioning Group about depression in Plymouth as
                it relates to health care workers, to be used as an educational tool for those interested in learning about how depression affects
                health care professionals in Plymouth. It provides the data in both a human readable format, as well as a semantic markup of the data for
                machine-to-machine use.
            </p>
            <p>The data page contains a table with the data presented in a human readable format. If you wish to access the machine readable linked data
                markup, call the <b>depression</b> resource from the base URL  <a href="http://web.socem.plymouth.ac.uk/COMP2001/hjenkins/depression">http://web.socem.plymouth.ac.uk/COMP2001/hjenkins/depression</a>
                This will provide you with the JSON-LD markup for the data from the North East & West Devon NHS CCG. You may also click the "JSON-LD" tab to access
                this.
            </p>
        </div>

        <div class = "image_container">
            <img src="../assets/images/Plymouth.jpg" alt="Plymouth Hoe">
        </div>


</body>

</html>

<?php include_once 'footer.php'; ?>