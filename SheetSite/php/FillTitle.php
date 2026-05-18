<?php
    require_once('dbprovider.php');
    $db = new DbProvider;
    switch($_POST['categoryTitle'])
    {
        case 'groups':
            {
                echo "<option value=''>Выберите группу</option>";
                $groups = $db->GetGroupsList()->fetchAll();
                foreach($groups as $value){
                    echo"<option value='$value[0]'>$value[0]</option>";
                }
            }break;
        case 'teachers':
            {
                echo "<option value=''>Выберите преподователя</option>";
                $teachers = $db->GetTeacherList()->fetchAll();
                foreach($teachers as $value){
                    echo"<option value='$value[0]'>$value[0]</option>";
                }
            }break;
    }
?>