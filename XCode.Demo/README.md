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

[XCode分析报告](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md)

# NewLife.XCode 竞品分析报告

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#newlifexcode-%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A)

> 版本：v2.0 | 日期：2026-09-01

## 1. 概述

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#1-%E6%A6%82%E8%BF%B0)

本报告对比 **NewLife.XCode**（数据中间件 / 超级 ORM）与当前 .NET 生态中主流 ORM/数据访问库，从功能覆盖、性能、依赖、许可证、社区活跃度等维度进行综合评估。功能目标见[需求文档](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/%E9%9C%80%E6%B1%82%E6%96%87%E6%A1%A3.md)，完整功能状态见[功能模块清单](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/%E5%8A%9F%E8%83%BD%E6%A8%A1%E5%9D%97%E6%B8%85%E5%8D%95.md)。

XCode 定位：高性能 .NET 数据中间件，聚焦"添删改查 + 极致性能 + 海量数据"，内置多级缓存、自动建模/迁移、分表分库、强类型查询、跨库迁移，单表生产实践达百亿级，查询吞吐可达十亿级 QPS（配合缓存策略）。

> 本版为**全新重做版**（v2.0），所有硬数据（版本号 / Stars / 下载量 / 维护状态）均于 2026-09-01 通过 GitHub API 与 NuGet API 联网核验，非凭记忆填写。

---

## 2. 竞品概览

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#2-%E7%AB%9E%E5%93%81%E6%A6%82%E8%A7%88)

|库名|类型|许可证|最新版本|版本来源|GitHub Stars|NuGet 总下载|定位|
|---|---|---|---|---|---|---|---|
|**NewLife.XCode**|数据中间件/超级ORM|MIT|12.3.2026.1024|NuGet|102|53.6万|高性能数据中间件，多级缓存 + 分表分库 + 20 种数据库|
|**Entity Framework Core**|重量级 ORM|MIT|10.0.11|NuGet + GitHub Release (2026-08-11)|14,785|24.5亿|.NET 官方标准 ORM，LINQ + 迁移 + AOT|
|**Dapper**|微 ORM|Apache-2.0|2.1.79|NuGet|18,372|7.53亿|极致轻量 SQL 映射器，零依赖|
|**FreeSql**|国产全功能 ORM|MIT|3.5.311|NuGet + GitHub Release (2026-07-31)|4,405|606万|全功能国产 ORM，AOT + CodeFirst + 丰富数据库|
|**SqlSugar**|国产 ORM|MIT|5.1.4.218|NuGet (SqlSugarCore)|5,831|1,147万¹|轻量国产 ORM，AOT + MongoDB + 分库分表|
|**linq2db**|类型安全 SQL|MIT|6.4.0|NuGet + GitHub Release (2026-08-07)|3,322|2,663万|编译期类型安全 SQL，CTE/窗口函数强|
|**NHibernate**|重量级 ORM|LGPL-2.1|5.7.0|NuGet|2,174|8,119万|经典企业级 ORM，持久化框架元老|
|**Chloe**|轻量 ORM|MIT|5.56.0|NuGet|1,544|70万|轻量国产 ORM，Lambda 表达式查询|
|**ShardingCore**|分库分表中间件|MIT|7.10.2.2|NuGet + GitHub Release (2026-07-29)|1,285|159万|EF Core 分库分表读写分离方案|
|**ServiceStack.OrmLite**|ORM|BSD-3-Clause|10.1.4|NuGet|5,498²|1,188万|ServiceStack 生态 ORM，SQL-first|
|**RepoDb**|混合 ORM|Apache-2.0|1.15.1|NuGet|1,895|299万|混合 ORM（Dapper 轻量 + EF 缓存/跟踪）|

> ¹ SqlSugar 合计下载 = SqlSugarCore（976万）+ SqlSugar/.NET Framework 版（171万）。 ² ServiceStack 的 Stars 为整个 ServiceStack 仓库（含 OrmLite 等多个子库）。

---

## 3. 功能对比矩阵

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#3-%E5%8A%9F%E8%83%BD%E5%AF%B9%E6%AF%94%E7%9F%A9%E9%98%B5)

> 标记：✅ 完整支持 | ⚠️ 部分可用 | ❌ 不支持 | — 不适用 主矩阵对比 8 个核心 ORM 竞品；ShardingCore 为分库分表专项竞品，在 §3.5 单列对比。

### 3.1 基础 CRUD 与数据操作

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#31-%E5%9F%BA%E7%A1%80-crud-%E4%B8%8E%E6%95%B0%E6%8D%AE%E6%93%8D%E4%BD%9C)

|功能|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|NHibernate|Chloe|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|单表 CRUD|✅|✅|✅|✅|✅|✅|✅|✅|
|主键/索引查询|✅|✅|✅|✅|✅|✅|✅|✅|
|批量插入|✅|✅|✅|✅|✅|✅|✅|✅|
|批量更新/删除|✅|⚠️|✅|✅|✅|✅|⚠️|✅|
|存储过程|✅|✅|✅|✅|✅|✅|✅|⚠️|
|原生 SQL 支持|✅|✅|✅|✅|✅|✅|✅|✅|
|动态对象映射|✅|✅|✅|✅|✅|✅|✅|✅|
|多结果集|✅|✅|✅|✅|✅|✅|✅|❌|

### 3.2 模型与代码生成

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#32-%E6%A8%A1%E5%9E%8B%E4%B8%8E%E4%BB%A3%E7%A0%81%E7%94%9F%E6%88%90)

|功能|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|NHibernate|Chloe|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|XML 模型驱动|✅|❌|❌|❌|❌|⚠️|✅|❌|
|代码生成器 (CLI)|✅|⚠️|❌|✅|✅|✅|⚠️|❌|
|反向工程 (DbFirst)|✅|✅|❌|✅|✅|✅|✅|✅|
|自动迁移 (CodeFirst)|✅|✅|❌|✅|✅|⚠️|✅|✅|
|业务分部类不覆盖|✅|⚠️|—|—|—|—|—|—|
|Fluent API 配置|❌|✅|❌|✅|✅|✅|✅|✅|
|Attribute 标注|✅|✅|❌|✅|✅|✅|✅|✅|

> XCode 的 XML 模型驱动是独特优势：数据类每次覆盖、业务分部类首次生成后不覆盖，避免代码生成与手写代码冲突。

### 3.3 查询 DSL 与表达式

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#33-%E6%9F%A5%E8%AF%A2-dsl-%E4%B8%8E%E8%A1%A8%E8%BE%BE%E5%BC%8F)

|功能|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|NHibernate|Chloe|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|LINQ 查询|✅|✅|❌|✅|✅|✅|✅|✅|
|强类型表达式 (链式)|✅|✅|❌|✅|✅|✅|✅|✅|
|WhereExpression 链式|✅|❌|❌|⚠️|⚠️|❌|❌|❌|
|查询条件组合 (&/\|)|✅|⚠️|❌|✅|✅|✅|⚠️|✅|
|分页 (Pager/PageFindAll)|✅|✅|⚠️|✅|✅|✅|✅|✅|
|排序字段投影|✅|✅|⚠️|✅|✅|✅|✅|✅|
|导航属性/关联查询|⚠️|✅|⚠️|✅|✅|✅|✅|✅|
|CTE / 窗口函数|⚠️|⚠️|❌|⚠️|⚠️|✅|⚠️|❌|
|内存联表（规避 JOIN）|✅|❌|❌|❌|❌|❌|❌|❌|

> **linq2db 6.4.0 强化窗口函数**：新增 `Sql.Window.*` fluent API，覆盖排名/偏移/值/聚合/统计/回归/有序集合/分布函数，支持 ROWS/RANGE/GROUPS 帧、命名窗口、FILTER、NULLS FIRST/LAST 等，编译期类型安全。XCode 的 WindowFunction 静态助手目前未与 LINQ 表达式树集成，此差距被进一步拉大。
> 
> XCode 独有"内存联表"策略：先查主表缓存命中，再在内存中做伪联表，避免复杂 JOIN 开销。

### 3.4 缓存体系

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#34-%E7%BC%93%E5%AD%98%E4%BD%93%E7%B3%BB)

|功能|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|NHibernate|Chloe|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|实体缓存 (整表)|✅|❌|❌|⚠️|⚠️|❌|✅|❌|
|单对象缓存 (主键/从键)|✅|❌|❌|⚠️|⚠️|❌|✅|❌|
|字段缓存 (FieldCache)|✅|❌|❌|❌|❌|❌|❌|❌|
|行数缓存 (Meta.Count)|✅|❌|❌|❌|❌|❌|❌|❌|
|数据层缓存 (DbCache)|✅|❌|❌|❌|❌|❌|❌|❌|
|缓存过期策略 (60s 默认)|✅|❌|❌|✅|✅|❌|✅|❌|
|写操作即时失效|✅|❌|—|✅|✅|—|✅|—|
|事务缓存一致性|✅|❌|—|⚠️|⚠️|—|✅|—|
|二级缓存 (分布式)|✅|❌|❌|⚠️|⚠️|❌|✅|❌|

> XCode 多级缓存体系是其**最大差异化优势**，针对"读多写少"场景深度优化。行数缓存、单对象缓存、整表缓存三阶梯覆盖不同数据量级。配合 NewLife.Redis 可实现跨进程缓存一致性。EF Core 依赖第三方（EFCoreSecondLevelCacheInterceptor）才能获得二级缓存。

### 3.5 分表分库

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#35-%E5%88%86%E8%A1%A8%E5%88%86%E5%BA%93)

|功能|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|NHibernate|Chloe|ShardingCore|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|表级分片|✅|❌|❌|✅|✅|❌|❌|❌|✅|
|时间分片|✅|❌|❌|⚠️|⚠️|❌|❌|❌|✅|
|主键哈希分片|✅|❌|❌|✅|✅|❌|❌|❌|✅|
|分片透明路由|✅|❌|❌|⚠️|⚠️|❌|❌|❌|✅|
|跨分片查询|✅|❌|❌|⚠️|❌|❌|❌|❌|✅|
|动态扩容策略|✅|❌|❌|❌|❌|❌|❌|❌|⚠️|
|读写分离|✅|⚠️|❌|✅|✅|❌|⚠️|❌|✅|

> XCode 分片能力在国产 ORM 中处于前列，时间分片 + 跨分片查询（AutoShard）+ 动态扩容具备独特优势，百亿级生产验证。ShardingCore 是 EF Core 生态下的分库分表专用中间件（零业务代码入侵），2026-07 仓库迁移至 `xuejmnet/sharding-core`，仍在活跃维护。

### 3.6 数据库支持

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#36-%E6%95%B0%E6%8D%AE%E5%BA%93%E6%94%AF%E6%8C%81)

|数据库|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|NHibernate|Chloe|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|SQL Server|✅|✅|✅|✅|✅|✅|✅|✅|
|MySQL/MariaDB|✅|✅|✅|✅|✅|✅|✅|✅|
|PostgreSQL|✅|✅|✅|✅|✅|✅|✅|✅|
|Oracle|✅|⚠️|✅|✅|✅|✅|✅|✅|
|SQLite|✅|✅|✅|✅|✅|✅|✅|✅|
|达梦 (DM)|✅|❌|✅|✅|✅|❌|❌|✅|
|人大金仓 (Kingbase)|✅|❌|✅|✅|✅|❌|❌|✅|
|瀚高 (HighGo)|✅|❌|✅|✅|✅|❌|❌|❌|
|DB2|✅|❌|✅|❌|✅|✅|✅|❌|
|TDengine|✅|❌|✅|✅|✅|❌|❌|❌|
|InfluxDB|✅|❌|✅|❌|❌|❌|❌|❌|
|ClickHouse|✅|❌|✅|✅|✅|✅|❌|❌|
|DuckDB|✅|❌|✅|✅|✅|❌|❌|❌|
|MongoDB|✅|❌|❌|❌|✅|❌|❌|❌|
|Hana (SAP HANA)|✅|❌|✅|❌|❌|❌|❌|❌|
|IRIS (InterSystems)|✅|❌|❌|❌|❌|❌|❌|❌|
|VastBase|✅|❌|✅|❌|❌|❌|❌|❌|
|Network（网络虚拟DB）|✅|❌|❌|❌|❌|❌|❌|❌|
|NovaDb（NewLife自研）|✅|❌|❌|❌|❌|❌|❌|❌|

> XCode 对国产数据库（达梦/金仓/瀚高）和时序数据库（TDengine/InfluxDB）的支持在同类竞品中领先。最新 Provider 覆盖 ClickHouse/DuckDB/MongoDB/Hana/IRIS/VastBase/Network/NovaDb，覆盖列存、嵌入式 OLAP、文档数据库、内存计算、多模型、网络虚拟数据库等多种类型。

### 3.7 高级特性

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#37-%E9%AB%98%E7%BA%A7%E7%89%B9%E6%80%A7)

|功能|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|NHibernate|Chloe|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|自动建表/加字段|✅|✅|❌|✅|✅|⚠️|✅|✅|
|ETL 数据管道|🟡|❌|❌|❌|❌|❌|❌|❌|
|数据备份/恢复|✅|❌|❌|❌|❌|❌|❌|❌|
|数据库HTTP服务 (DbService)|✅|❌|❌|❌|❌|❌|❌|❌|
|数据模拟压测|✅|❌|❌|❌|❌|❌|❌|❌|
|多租户支持|✅|⚠️|❌|⚠️|❌|❌|❌|❌|
|实体拦截器 (AOP)|✅|✅|❌|✅|✅|⚠️|✅|❌|
|脏数据跟踪|✅|✅|❌|✅|✅|❌|✅|❌|
|弱类型添删改查 (IEntityFactory)|✅|❌|❌|❌|❌|❌|❌|❌|
|增量累加字段 (AdditionalFields)|✅|❌|❌|❌|❌|❌|❌|❌|
|实体队列/异步批写|✅|❌|❌|❌|❌|❌|❌|❌|
|分布式配置中心|✅|❌|❌|❌|❌|❌|❌|❌|
|树形实体|✅|❌|❌|⚠️|⚠️|❌|❌|❌|
|数据权限|✅|⚠️|❌|✅|✅|❌|⚠️|❌|
|统计/聚合扩展|✅|⚠️|❌|⚠️|⚠️|⚠️|⚠️|❌|
|AOT/NativeAOT 支持|⚠️|⚠️|✅|✅|✅|❌|❌|❌|

> XCode 在 DbService、数据模拟压测、多租户、实体队列、分布式配置中心等企业级特性上大幅领先，体现"数据中间件"而非单纯"ORM"的定位。ETL 抽取器保留（完整引擎已移除）。XCode 已完成 AOT 兼容性实测评估（2026-10，见《AOT兼容性分析》）：2026-10-13 立项实施，阶段 1/2/3/5 落地（核心回路 NativeAOT 冒烟 9/9 含真库 CRUD、告警清零、冒烟工程与 CI 入库），距完整 AOT 支持仍有静态化通道（可选增强）与驱动矩阵专项待完善，是保持关注的主要差距之一。

---

## 4. 非功能综合对比

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#4-%E9%9D%9E%E5%8A%9F%E8%83%BD%E7%BB%BC%E5%90%88%E5%AF%B9%E6%AF%94)

### 4.1 依赖与体积

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#41-%E4%BE%9D%E8%B5%96%E4%B8%8E%E4%BD%93%E7%A7%AF)

|库名|外部依赖数|包体积|运行时内存特征|
|---|---|---|---|
|**XCode**|1 (NewLife.Core)|2.22 MB|元数据缓存常驻，按需加载|
|EF Core|20+ (含 Provider)|~1.5 MB + Provider|DbContext 实例较重|
|Dapper|0|576 KB|极轻量|
|FreeSql|0|3.16 MB|中量级，大量表达式缓存|
|SqlSugar|0|897 KB|轻量级|
|linq2db|0|~2 MB|中量级|
|NHibernate|10+|~3 MB|重量级，SessionFactory 较重|
|Chloe|0|~500 KB|轻量级|

> XCode 仅依赖 NewLife.Core 一个基础库（自研生态基础），与同类 ORM 相比包体积适中。

### 4.2 框架兼容性

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#42-%E6%A1%86%E6%9E%B6%E5%85%BC%E5%AE%B9%E6%80%A7)

|库名|net45|net461|netstandard2.0|netstandard2.1|net6.0+|net8.0+|net10.0+|
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
|**XCode**|✅|✅|✅|✅|✅|✅|✅|
|EF Core|❌|❌|✅|✅|✅|✅|✅|
|Dapper|❌|✅|✅|✅|✅|✅|✅|
|FreeSql|✅|✅|✅|✅|✅|✅|✅|
|SqlSugar|✅|✅|✅|✅|✅|✅|✅|
|linq2db|❌|❌|✅|✅|✅|✅|✅|
|NHibernate|❌|✅|✅|✅|✅|✅|✅|
|Chloe|❌|⚠️|✅|✅|✅|✅|✅|

> XCode 对 .NET Framework 的向下兼容（net45 起）在国产 ORM 中最为激进，适合老旧系统升级场景。当前仓库 csproj 已声明 net10.0 目标框架（开发中版本 12.2.2026.901）。

### 4.3 许可证风险

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#43-%E8%AE%B8%E5%8F%AF%E8%AF%81%E9%A3%8E%E9%99%A9)

|库名|许可证|商业使用|修改/再发行|风险等级|
|---|---|---|---|---|
|**XCode**|MIT|✅ 允许|✅ 允许（可换品牌名私有化）|🟢 零风险|
|EF Core|MIT|✅ 允许|✅ 允许|🟢 零风险|
|Dapper|Apache-2.0|✅ 允许|✅ 允许|🟢 零风险|
|FreeSql|MIT|✅ 允许|✅ 允许|🟢 零风险|
|SqlSugar|MIT|✅ 允许|✅ 允许|🟢 零风险|
|linq2db|MIT|✅ 允许|✅ 允许|🟢 零风险|
|NHibernate|LGPL-2.1|✅ 允许|⚠️ 修改需开源|🟡 需注意|
|Chloe|MIT|✅ 允许|✅ 允许|🟢 零风险|
|ShardingCore|MIT|✅ 允许|✅ 允许|🟢 零风险|
|ServiceStack.OrmLite|BSD-3-Clause|✅ 允许|✅ 允许（保留版权声明）|🟢 零风险|
|RepoDb|Apache-2.0|✅ 允许|✅ 允许|🟢 零风险|

> 注意：v1.0 报告标注 SqlSugar 许可证为"自定义（开源非 MIT）"，经 2026-09-01 核验 GitHub 仓库，SqlSugar 已采用 **MIT** 许可证（`DotNetNext/SqlSugar` 仓库 license=MIT），风险等级从 🟡 降为 🟢。XCode 采用 MIT 且明确允许替换品牌名私有化，商业友好度最高。

### 4.4 维护状态（2026-09-01 核验）

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#44-%E7%BB%B4%E6%8A%A4%E7%8A%B6%E6%80%812026-09-01-%E6%A0%B8%E9%AA%8C)

|库名|状态|最近发版|活跃度信号|
|---|---|---|---|
|**XCode**|🟢 活跃|12.1.2026.801（NuGet 最新发布）|仓库每日提交，持续迭代|
|EF Core|🟢 活跃|10.0.11（2026-08-11）|.NET 官方节奏，月度补丁|
|Dapper|🟢 活跃|2.1.79（NuGet）|稳定维护，低频发版|
|FreeSql|🟢 活跃|3.5.311（2026-07-31）|月度发版，作者持续投入|
|SqlSugar|🟢 活跃|5.1.4.218（NuGet）|NuGet 高频发版，GitHub Release 滞后|
|linq2db|🟢 活跃|6.4.0（2026-08-07）|3 个月一发大版本，功能密集|
|NHibernate|🟡 维护模式|5.7.0（NuGet）|低频更新，社区生态稳定|
|Chloe|🟡 低活跃|5.56.0（NuGet）|最近提交 2026-07，个人维护|
|ShardingCore|🟢 活跃|7.x.2.2（2026-07-29）|仓库迁移至 xuejmnet/sharding-core 后持续更新|
|ServiceStack.OrmLite|🟢 活跃|10.1.4（NuGet）|ServiceStack 生态持续迭代|
|RepoDb|🟢 活跃|1.15.1（NuGet）|持续维护|

### 4.5 性能特征

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#45-%E6%80%A7%E8%83%BD%E7%89%B9%E5%BE%81)

|维度|XCode|EF Core|Dapper|FreeSql|SqlSugar|linq2db|
|---|:-:|:-:|:-:|:-:|:-:|:-:|
|单表查询性能|★★★★★|★★★|★★★★★|★★★★|★★★★|★★★★|
|批量写入性能|★★★★★|★★★|★★★★★|★★★★|★★★★|★★★★|
|复杂查询性能|★★★|★★★★|★★★★★|★★★★|★★★★|★★★★★|
|缓存命中性能|★★★★★|—|—|★★★|★★★|—|
|大表（亿级）分页|★★★★★|★★★|★★★★|★★★★|★★★★|★★★★|
|内存占用|★★★|★★|★★★★★|★★★|★★★★|★★★|
|启动速度|★★★|★★|★★★★★|★★★|★★★★|★★★|

> XCode 在缓存命中场景（读多写少、热点数据）和批量操作场景下性能显著优于竞品；linq2db 在复杂查询（CTE/窗口函数）表达力上领先。

---

## 5. 差距分析

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#5-%E5%B7%AE%E8%B7%9D%E5%88%86%E6%9E%90)

### 5.1 本项目优势

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#51-%E6%9C%AC%E9%A1%B9%E7%9B%AE%E4%BC%98%E5%8A%BF)

|优势领域|详情|
|---|---|
|**多级缓存体系**|EntityCache + SingleCache + Meta.Count + DbCache 四层缓存，竞品无法比拟|
|**分表分库**|时间分片 + 透明路由 + 跨分片查询 + 动态扩容，百亿级生产验证|
|**国产数据库支持**|达梦/金仓/瀚高/TDengine/InfluxDB 原生支持领先同类|
|**企业级数据中间件**|备份恢复、实体队列、配置中心、DbService、数据模拟压测，远超纯 ORM 定位|
|**模型驱动代码生成**|XML→代码生成策略（数据类覆盖 + 业务类保留）设计独特且实用|
|**内存联表策略**|独有模式，规避复杂 JOIN 开销，适合缓存优先架构|
|**兼容性**|net45 起兼容，MIT 协议可替换品牌私有化，商业友好度最高|
|**生态协同**|与 NewLife.Core/Cube/Redis/Stardust/AntJob 深度集成|

### 5.2 待补齐差距

[](https://github.com/newlifex/newlife.xcode/blob/master/Doc/%E7%AB%9E%E5%93%81%E5%88%86%E6%9E%90%E6%8A%A5%E5%91%8A.md#52-%E5%BE%85%E8%A1%A5%E9%BD%90%E5%B7%AE%E8%B7%9D)

|差距领域|优先级|竞品参考|说明|
|---|:-:|---|---|
|**导航属性/关联查询**|⚠️ 部分实现|EF Core / FreeSql / linq2db|Include(Type) 预加载整表缓存 + NavigationLoader 批量 N+1 优化 + GetNavigation 惰性加载（10s 缓存）。linq2db 6.4.0 新增 KeyedQuery/CteUnion 两种 eager-loading 策略，差距值得关注。缺失：Lambda 表达式 Include、代理延迟加载、LINQ 自动 LEFT JOIN|
|**窗口函数 / CTE**|⚠️ 部分实现|linq2db|XCode 有 WindowFunction 静态助手生成 ROW_NUMBER/RANK/DENSE_RANK SQL，但未与 LINQ 表达式树集成。linq2db 6.4.0 的 `Sql.Window.*` fluent API 已实现编译期安全 + 全帧控制，差距被拉大|
|**AOT / NativeAOT 支持**|🟡 中|FreeSql / SqlSugar / Dapper|XCode 有限支持（2026-10 完成实测评估；已立项实施，阶段 1/2/3/5 落地：核心回路原生冒烟 9/9 通过（含真库 CRUD）、告警清零、冒烟工程与 CI，见《AOT兼容性分析》）。FreeSql/SqlSugar 已支持，适合云原生 Serverless 场景|
|**社区规模和国际影响力**|🟡 中|EF Core / Dapper|XCode Stars 102 vs EF Core 14.8k，加强英文文档和社区推广|