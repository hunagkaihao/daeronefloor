-- 创建库位表
CREATE TABLE `StockLocations` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `LocationCode` varchar(50) NOT NULL COMMENT '库位编号',
  `LocationStatus` varchar(20) DEFAULT 'NoHave' COMMENT '库位状态：NoHave-空闲，Have-有货',
  `RunStatus` varchar(20) DEFAULT 'enable' COMMENT '运行状态：select-选中，enable-启用',
  `Remark` varchar(500) NULL COMMENT '备注',
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_StockLocations_LocationCode` (`LocationCode`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='库位表';

-- 创建任务表
CREATE TABLE `LocationTasks` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `TaskCode` varchar(50) NOT NULL COMMENT '任务编号',
  `PointA` varchar(50) NULL COMMENT 'A点',
  `PointD` varchar(50) NULL COMMENT 'D点',
  `TaskStatus` varchar(20) DEFAULT '执行中' COMMENT '任务状态：执行中，已完成',
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NULL,
  `CompletedAt` datetime(6) NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_LocationTasks_TaskCode` (`TaskCode`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='任务表';

