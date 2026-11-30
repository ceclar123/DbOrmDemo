# NewLife.XCode 单表 CRUD

本示例使用 `.NET 10`、最新稳定版 `NewLife.XCode` 和 MySQL 提供程序，实现 `student` 表的控制台增删改查。

## 1. 初始化数据库

使用 MySQL 客户端执行下面的完整 SQL。建表顺序为学生、教师、课程、成绩，符合外键依赖关系。

```sql
CREATE DATABASE `school_demo` DEFAULT CHARACTER SET utf8mb4;
USE `school_demo`;

CREATE TABLE `student` (
  `id` bigint(20) unsigned NOT NULL AUTO_INCREMENT COMMENT '主键',
  `gmt_create` datetime(3) NOT NULL COMMENT '创建时间',
  `gmt_modified` datetime(3) NOT NULL COMMENT '修改时间',
  `student_no` varchar(20) NOT NULL COMMENT '学号',
  `student_name` varchar(50) NOT NULL COMMENT '姓名',
  `gender` char(1) NOT NULL DEFAULT '' COMMENT '性别',
  `birthday` date DEFAULT NULL COMMENT '出生日期',
  `class_name` varchar(50) NOT NULL DEFAULT '' COMMENT '班级',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_student_no` (`student_no`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='学生表';

CREATE TABLE `teacher` (
  `id` bigint(20) unsigned NOT NULL AUTO_INCREMENT COMMENT '主键',
  `gmt_create` datetime(3) NOT NULL COMMENT '创建时间',
  `gmt_modified` datetime(3) NOT NULL COMMENT '修改时间',
  `teacher_no` varchar(20) NOT NULL COMMENT '工号',
  `teacher_name` varchar(50) NOT NULL COMMENT '姓名',
  `title` varchar(50) NOT NULL DEFAULT '' COMMENT '职称',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_teacher_no` (`teacher_no`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='教师表';

CREATE TABLE `course` (
  `id` bigint(20) unsigned NOT NULL AUTO_INCREMENT COMMENT '主键',
  `gmt_create` datetime(3) NOT NULL COMMENT '创建时间',
  `gmt_modified` datetime(3) NOT NULL COMMENT '修改时间',
  `course_no` varchar(20) NOT NULL COMMENT '课程编号',
  `course_name` varchar(100) NOT NULL COMMENT '课程名称',
  `teacher_id` bigint(20) unsigned DEFAULT NULL COMMENT '任课教师ID',
  `credit` decimal(4,1) NOT NULL DEFAULT 0.0 COMMENT '学分',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_course_no` (`course_no`),
  KEY `idx_teacher_id` (`teacher_id`),
  CONSTRAINT `fk_course_teacher` FOREIGN KEY (`teacher_id`) REFERENCES `teacher` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='课程表';

CREATE TABLE `score` (
  `id` bigint(20) unsigned NOT NULL AUTO_INCREMENT COMMENT '主键',
  `gmt_create` datetime(3) NOT NULL COMMENT '创建时间',
  `gmt_modified` datetime(3) NOT NULL COMMENT '修改时间',
  `student_id` bigint(20) unsigned NOT NULL COMMENT '学生ID',
  `course_id` bigint(20) unsigned NOT NULL COMMENT '课程ID',
  `score` decimal(5,2) DEFAULT NULL COMMENT '成绩',
  `exam_date` date DEFAULT NULL COMMENT '考试日期',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_student_course` (`student_id`, `course_id`),
  KEY `idx_course_id` (`course_id`),
  CONSTRAINT `fk_score_student` FOREIGN KEY (`student_id`) REFERENCES `student` (`id`),
  CONSTRAINT `fk_score_course` FOREIGN KEY (`course_id`) REFERENCES `course` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='成绩表';

INSERT INTO `student` (`student_no`, `student_name`, `gender`, `birthday`, `class_name`, `gmt_create`, `gmt_modified`) VALUES
('S001', '张三', '男', '2005-03-12', '软件1班', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('S002', '李四', '女', '2005-07-21', '软件1班', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('S003', '王五', '男', '2004-11-02', '软件2班', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('S004', '赵六', '女', '2005-01-15', '软件2班', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('S005', '钱七', '男', '2005-09-09', '软件3班', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000');

INSERT INTO `teacher` (`teacher_no`, `teacher_name`, `title`, `gmt_create`, `gmt_modified`) VALUES
('T001', '刘老师', '讲师',   '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('T002', '陈老师', '副教授', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('T003', '孙老师', '教授',   '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000');

INSERT INTO `course` (`course_no`, `course_name`, `teacher_id`, `credit`, `gmt_create`, `gmt_modified`) VALUES
('C001', '数据库原理', 1, 3.0, '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('C002', '高等数学',   2, 4.0, '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('C003', 'Java程序设计', 1, 3.5, '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
('C004', '计算机网络', 3, 2.5, '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000');

INSERT INTO `score` (`student_id`, `course_id`, `score`, `exam_date`, `gmt_create`, `gmt_modified`) VALUES
(1, 1, 88.5, '2026-06-20', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
(1, 2, 92.0, '2026-06-21', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
(1, 3, 85.0, '2026-06-22', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
(2, 1, 78.0, '2026-06-20', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
(2, 2, 81.5, '2026-06-21', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000'),
(2, 4, 90.0, '2026-06-23', '2026-11-27 10:00:00.000', '2026-11-27 10:00:00.000');
```

## 2. 配置连接字符串

编辑 `appsettings.json`：

```json
{
  "ConnectionStrings": {
	"School": "Server=localhost;Port=3306;Database=school_demo;User ID=root;Password=你的密码;CharSet=utf8mb4;"
  }
}
```

程序默认读取 `ConnectionStrings:School`。部署环境也可以使用 `SCHOOL_DB_CONNECTION` 环境变量覆盖配置文件中的值。

## 3. 运行

```powershell
dotnet run --project .\XCode.Demo\XCode.Demo.csproj
```

程序启动后选择：

- `1`：查询全部学生
- `2`：新增学生
- `3`：按 ID 修改学生
- `4`：按 ID 删除学生
- `0`：退出

`student_no`、`teacher_no`、`course_no` 和学生课程组合的唯一约束由数据库保证。实体类分别为 `Student.cs`、`Teacher.cs`、`Course.cs` 和 `Score.cs`，XCode 连接名为 `school`。数据库连接配置位于 `appsettings.json`。

## 4. 查看日志

程序已引入 Serilog，日志会同时输出到控制台和 `logs/app-yyyyMMdd.log` 文件。`appsettings.json` 中已将 `XCode` 和 `NewLife` 日志类别设置为 `Debug`，因此运行 CRUD 操作时可以在控制台或日志文件中查看 XCode 数据访问层输出的 SQL；如需调整日志量，修改 `Serilog:MinimumLevel` 或对应的 `Override` 即可。
