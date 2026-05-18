<?php
	class DbProvider
	{
		// SQLite
		//private $dbConnectionPath = 'sqlite:C:\Users\PC\source\repos\LessionSheet\LessonsSheet\bin\Debug\netcoreapp3.1\LessonsSheet.db';
		//private $dbUser = '';
		//private $dbPass = '';

		// postgress
		private $dbConnectionPath = 'pgsql:host=localhost;port=5432;dbname=usersdb';	
		private $dbUser = 'postgres';
		private $dbPass = 'admin';

		public function __construct() {
			
		}

		public function GetGroupsList(){
			$db = $this->DbConnect();
			$sql = 'SELECT "ShortName" FROM "Groups" ORDER BY "ShortName"';
			$result = $db->query($sql);
			return $result;
		}

		public function GetTeacherList(){
			$db = $this->DbConnect();
			$sql = 'SELECT "FullName" FROM "Teachers" ORDER BY "FullName"';
			$result = $db->query($sql);
			return $result;
		}

		public function GetLessons($entityCategory, $value){
			
			$db = $this->DbConnect();
			$sqlWhere = 'WHERE "'.$entityCategory.'" = \''.$value.'\'';
			$sql = 'SELECT * FROM "Lessons" '.$sqlWhere.' ORDER BY "WeekDayIndex", "OrderNumber"';
			$result = $db->query($sql);
			return $result;
		}

		private function DbConnect()
		{
			 return new PDO($this->dbConnectionPath, $this->dbUser, $this->dbPass, array(
			 	PDO::ATTR_PERSISTENT => true
			 ));
		}
	}
?>