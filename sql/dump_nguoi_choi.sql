-- MySQL dump 10.13  Distrib 8.4.9, for Win64 (x86_64)
--
-- Host: localhost    Database: tantu
-- ------------------------------------------------------
-- Server version	8.4.9

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Dumping data for table `account`
--

LOCK TABLES `account` WRITE;
/*!40000 ALTER TABLE `account` DISABLE KEYS */;
INSERT INTO `account` (`account_id`, `ten_dang_nhap`, `mat_khau_hash`, `so_dien_thoai`, `tao_luc`, `khoa_den`) VALUES (1,'bot1','pbkdf2$100000$RVHb9+eNldhjlzel1PUkYw==$9vKg208WaI0Yac5nQjpQZLOM4/myABH/a+zw8P+Dc38=',NULL,'2026-12-13 13:21:05.412',NULL),(2,'bot2','pbkdf2$100000$FoG2WE8NLvXdSzrV8GCruQ==$XKLCW5ZxpEOx4Vc3WQUhhIGWLu7Uq+nOCByS6C0h9e8=',NULL,'2026-12-13 13:21:06.292',NULL),(3,'kt132248293','pbkdf2$100000$m/14rqgMPU1yUN9I1sz32g==$K39pEc4pcNpiO31qWp45TH2WhdrDKWpk8aSv3Sm/97c=',NULL,'2026-12-13 13:22:48.427',NULL),(4,'gm','pbkdf2$100000$ovd3ZztcxjbF2nsU3nJ88g==$zXRB8+D9YUnzrxbQMOCaHiGqGSIKBYVJAF1UVeZu5aY=',NULL,'2026-12-13 13:22:48.707',NULL),(5,'unity1','pbkdf2$100000$0f8xCCA4/Hz9LFccSpl3Uw==$ZNff1i/JSmcrM4TJojFqaakqqtQ+J/G4O+lt7cAYRgE=',NULL,'2026-12-13 13:30:03.998',NULL),(6,'a2','pbkdf2$100000$elAsud99PVVAJElGMe2AQQ==$MLNB+cUHcBDOqpeItt3xRcqbMVms3eoXSGGoYzyS8iA=',NULL,'2026-12-13 13:39:25.701',NULL),(7,'a1','pbkdf2$100000$WCiK4l2zOv3t33v83eeQnA==$rwuuWRdRDvND4w/lroETfQI/XdTQOkOCThNJNB6M3Y0=',NULL,'2026-12-13 13:39:45.874',NULL),(8,'a0thu','pbkdf2$100000$U8M+ZTy8ENbapQcqFkhHoQ==$ok2YNVA4WQRc03l9RZhn55uNnOiconmo6s9P535WJNw=',NULL,'2026-12-13 14:45:14.445',NULL),(9,'a0bot','pbkdf2$100000$u/wfLmChEPosof/9qn8oTw==$AeLauH2NquHb9cCm0Q8YsyKpZnTdNQgACto9vYMk9Q8=',NULL,'2026-12-13 14:45:24.428',NULL);
/*!40000 ALTER TABLE `account` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player`
--

LOCK TABLES `player` WRITE;
/*!40000 ALTER TABLE `player` DISABLE KEYS */;
INSERT INTO `player` (`player_id`, `account_id`, `ten`, `gioi`, `toc_mau`, `sect_id`, `level`, `realm_id`, `tu_vi`, `map_id`, `x`, `y`, `tang_cao`, `hp`, `mp`, `dao_tam`, `doi_dao_tam_con`, `tao_luc`, `online_cuoi`) VALUES (1,1,'Bot1','M',1,NULL,1,'REALM_01',0,'MAP_001',22,3,0,263,121,'CHUA',1,'2026-12-13 13:21:05.477','2026-12-13 13:30:17.877'),(2,2,'Bot2','M',1,NULL,1,'REALM_01',0,'MAP_001',25,18,0,263,121,'CHUA',1,'2026-12-13 13:21:06.341','2026-12-13 13:30:17.880'),(3,3,'Đạo132248293','F',2,NULL,1,'REALM_01',0,'MAP_001',20,8,0,263,121,'CHUA',1,'2026-12-13 13:22:48.490','2026-12-13 13:22:48.636'),(5,3,'B132248293','F',2,NULL,1,'REALM_01',0,'MAP_001',20,8,0,263,121,'CHUA',1,'2026-12-13 13:22:48.506',NULL),(6,3,'C132248293','F',2,NULL,1,'REALM_01',0,'MAP_001',20,8,0,263,121,'CHUA',1,'2026-12-13 13:22:48.515',NULL),(7,4,'QuảnTrò','F',2,NULL,1,'REALM_01',0,'MAP_101',14,8,0,263,121,'CHUA',1,'2026-12-13 13:22:48.753','2026-12-13 16:01:01.601'),(8,5,'ThửUnity','F',3,NULL,1,'REALM_01',0,'MAP_001',20,8,0,263,121,'CHUA',1,'2026-12-13 13:30:06.069','2026-12-13 13:31:21.397'),(9,6,'dug','M',0,NULL,1,'REALM_01',0,'MAP_001',18,9,0,263,121,'CHUA',1,'2026-12-13 13:39:37.024','2026-12-13 14:52:19.261'),(10,7,'test','F',0,NULL,1,'REALM_01',0,'MAP_001',19,8,0,263,121,'CHUA',1,'2026-12-13 13:39:51.333','2026-12-13 14:52:21.764'),(11,8,'ThuA0','M',1,NULL,1,'REALM_01',0,'MAP_001',20,8,0,263,121,'CHUA',1,'2026-12-13 14:45:16.645','2026-12-13 14:45:45.870'),(12,9,'BotA0','M',1,NULL,1,'REALM_01',0,'MAP_001',15,3,0,263,121,'CHUA',1,'2026-12-13 14:45:24.481','2026-12-13 14:46:25.107');
/*!40000 ALTER TABLE `player` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_potential`
--

LOCK TABLES `player_potential` WRITE;
/*!40000 ALTER TABLE `player_potential` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_potential` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_skill`
--

LOCK TABLES `player_skill` WRITE;
/*!40000 ALTER TABLE `player_skill` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_skill` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_item`
--

LOCK TABLES `player_item` WRITE;
/*!40000 ALTER TABLE `player_item` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_item` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_currency`
--

LOCK TABLES `player_currency` WRITE;
/*!40000 ALTER TABLE `player_currency` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_currency` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_quest`
--

LOCK TABLES `player_quest` WRITE;
/*!40000 ALTER TABLE `player_quest` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_quest` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_buff`
--

LOCK TABLES `player_buff` WRITE;
/*!40000 ALTER TABLE `player_buff` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_buff` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_mount`
--

LOCK TABLES `player_mount` WRITE;
/*!40000 ALTER TABLE `player_mount` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_mount` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `player_kiep_log`
--

LOCK TABLES `player_kiep_log` WRITE;
/*!40000 ALTER TABLE `player_kiep_log` DISABLE KEYS */;
/*!40000 ALTER TABLE `player_kiep_log` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `party`
--

LOCK TABLES `party` WRITE;
/*!40000 ALTER TABLE `party` DISABLE KEYS */;
/*!40000 ALTER TABLE `party` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `chat_log`
--

LOCK TABLES `chat_log` WRITE;
/*!40000 ALTER TABLE `chat_log` DISABLE KEYS */;
/*!40000 ALTER TABLE `chat_log` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `funnel_event`
--

LOCK TABLES `funnel_event` WRITE;
/*!40000 ALTER TABLE `funnel_event` DISABLE KEYS */;
/*!40000 ALTER TABLE `funnel_event` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Mật khẩu mọi tài khoản test đã đặt lại thành kiem123 (không xuất mã băm thật).
-- Dump completed on 2026-12-13 23:05:22
