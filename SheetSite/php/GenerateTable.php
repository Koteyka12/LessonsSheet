<?php
    require_once('dbprovider.php');
    $DaysWeek = ['ПН','ВТ','СР','ЧТ','ПТ','СБ','ВС'];
    $title = $_POST['title'];
    $db = new DbProvider;
    $fetch = $db->GetLessons("Group",$title)->fetchAll();
    switch($_POST['categoryTitle'])
    {
        case 'groups':
            {
                echo "<table>
                <tr>
                    <th></th>
                    <th width=10>№</th>
                    <th>Дисциплина</th>
                </tr>";
                $index=0;
                foreach($fetch as $val){
                    if($index != $val['WeekDayIndex'] ){
                        $index = $val['WeekDayIndex'];
                        if($index != 1)
                        echo"<tr><td colspan=4 class='space'>&nbsp</td></tr>";
                        echo"<tr><td rowspan=5 width=10>{$DaysWeek[$index]}</td>";
                    }
                    else
                     echo "<tr>";
                     echo"
                        <td width='10' >{$val['OrderNumber']}</td>";
                        if($val['Discipline']!=null)
                        echo"<td >{$val['Discipline']},<br>{$val['Teacher']},<br>{$val['Cabinet']}</td>";
                        else
                        echo"<td height=52></td>";
                     echo "</tr>";
                     
                    
                }
            }break;
        case 'teachers':
            {

            }break;
    }
?>