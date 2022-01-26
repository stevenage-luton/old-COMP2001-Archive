<?php

/*** set the content type header ***/
/*** Without this header, it wont work ***/
header("Content-type: text/css");


$font_family = 'Gill Sans MT, Gill Sans MT, sans-serif';
$font_size = '16px';
$text_color = '#E0E0E0';
$border = '1px solid';
$background_color = '#27343A';
$primary_color = '#3A828E';
$secondary_color = '#65B2bE';
$hover_color = '#78C8C8';
?>

a:link {
color: <?=$secondary_color?>;
}

a:visited {
color: #D3D3D3;
}


body {
margin:0;
color: <?=$text_color?>;
background-color: <?=$background_color?>;
}

table {
margin-left: auto;
margin-right: auto;
padding-bottom: 1%;
}

th {
font-family: <?=$font_family?>;
font-size: <?=$font_size?>;
background: <?=$primary_color?>;
color: #FFF;
padding: 14px 16px;
text-align: center;
}

td {
font-family: <?=$font_family?>;
font-size: <?=$font_size?>;
text-align: center;
padding: 10px 10px;
}

tr {
background: <?=$secondary_color?>;
}

tr:hover {background-color: <?=$hover_color?>;}

.navbar {
overflow: hidden;
background-color: <?=$primary_color?>;
}

.navbar a {
float: left;
font-family: <?=$font_family?>;
color: #f2f2f2;
text-align: center;
padding: 14px 16px;
text-decoration: none;
font-size: 17px;
}

.navbar a:hover {
background-color: #78C8C8;
color: white;
}

.navbar a.active {
background-color: #5FC9BF;
color: white;
}

.footer {
position: fixed;
font-family: <?=$font_family?>;
left: 0;
bottom: 0;
padding: 14px;
width: 100%;
background-color: <?=$primary_color?>;
color: white;
text-align: center;
}

img{
position: absolute;
top: 0;
left: 0;
bottom: 0;
right: 0;
object-fit: cover;
object-position: 50% 100%;
width: 100%; /* to keep proportions */
height: 100%; /* to keep proportions */
margin: auto auto 0; /* position to bottom and center */
}

.image_container{
position: relative;
width: 100%;
height: 100%;
}

.text_container {
padding: 10px 50px;
padding-bottom: 20px;
font-family: <?=$font_family?>;
text-align: justify;
text-justify: inter-word;
}

.row{
margin-top: 5%;
margin-left: auto;
margin-right: auto;
}

.center_table{

}
