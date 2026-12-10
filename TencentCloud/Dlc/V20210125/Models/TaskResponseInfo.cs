/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class TaskResponseInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务所属Database的名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// 任务数据量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataAmount")]
        public long? DataAmount{ get; set; }

        /// <summary>
        /// 任务Id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 计算耗时，单位： ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedTime")]
        public long? UsedTime{ get; set; }

        /// <summary>
        /// 任务输出路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPath")]
        public string OutputPath{ get; set; }

        /// <summary>
        /// 任务创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 任务状态：0 初始化， 1 执行中， 2 执行成功，3 数据写入中，4 排队中。-1 执行失败，-3 已取消。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// 任务SQL类型，DDL|DML等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLType")]
        public string SQLType{ get; set; }

        /// <summary>
        /// 任务SQL语句
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQL")]
        public string SQL{ get; set; }

        /// <summary>
        /// 结果是否过期。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultExpired")]
        public bool? ResultExpired{ get; set; }

        /// <summary>
        /// 数据影响统计信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowAffectInfo")]
        public string RowAffectInfo{ get; set; }

        /// <summary>
        /// 任务结果数据表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSet")]
        public string DataSet{ get; set; }

        /// <summary>
        /// 失败信息, 例如：errorMessage。该字段已废弃。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Error")]
        public string Error{ get; set; }

        /// <summary>
        /// 任务执行进度num/100(%)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Percentage")]
        public long? Percentage{ get; set; }

        /// <summary>
        /// 任务执行输出信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputMessage")]
        public string OutputMessage{ get; set; }

        /// <summary>
        /// 执行SQL的引擎类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// 任务进度明细
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProgressDetail")]
        public string ProgressDetail{ get; set; }

        /// <summary>
        /// 任务结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 计算资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineId")]
        public string DataEngineId{ get; set; }

        /// <summary>
        /// 执行sql的子uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateUin")]
        public string OperateUin{ get; set; }

        /// <summary>
        /// 计算资源名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineName")]
        public string DataEngineName{ get; set; }

        /// <summary>
        /// 导入类型是本地导入还是cos
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputType")]
        public string InputType{ get; set; }

        /// <summary>
        /// 导入配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputConf")]
        public string InputConf{ get; set; }

        /// <summary>
        /// 数据条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataNumber")]
        public long? DataNumber{ get; set; }

        /// <summary>
        /// 查询数据能不能下载
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanDownload")]
        public bool? CanDownload{ get; set; }

        /// <summary>
        /// 用户别名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAlias")]
        public string UserAlias{ get; set; }

        /// <summary>
        /// spark应用作业名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkJobName")]
        public string SparkJobName{ get; set; }

        /// <summary>
        /// spark应用作业Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkJobId")]
        public string SparkJobId{ get; set; }

        /// <summary>
        /// spark应用入口jar文件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkJobFile")]
        public string SparkJobFile{ get; set; }

        /// <summary>
        /// spark ui url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UiUrl")]
        public string UiUrl{ get; set; }

        /// <summary>
        /// 任务耗时，单位： ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTime")]
        public long? TotalTime{ get; set; }

        /// <summary>
        /// spark app job执行task的程序入口参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdArgs")]
        public string CmdArgs{ get; set; }

        /// <summary>
        /// 集群镜像大版本名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageVersion")]
        public string ImageVersion{ get; set; }

        /// <summary>
        /// driver规格：small,medium,large,xlarge；内存型(引擎类型)：m.small,m.medium,m.large,m.xlarge
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DriverSize")]
        public string DriverSize{ get; set; }

        /// <summary>
        /// executor规格：small,medium,large,xlarge；内存型(引擎类型)：m.small,m.medium,m.large,m.xlarge
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutorSize")]
        public string ExecutorSize{ get; set; }

        /// <summary>
        /// 指定executor数量，最小值为1，最大值小于集群规格
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutorNums")]
        public ulong? ExecutorNums{ get; set; }

        /// <summary>
        /// 指定executor max数量（动态配置场景下），最小值为1，最大值小于集群规格（当ExecutorMaxNumbers小于ExecutorNums时，改值设定为ExecutorNums）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutorMaxNumbers")]
        public ulong? ExecutorMaxNumbers{ get; set; }

        /// <summary>
        /// 任务公共指标数据
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommonMetrics")]
        public CommonMetrics CommonMetrics{ get; set; }

        /// <summary>
        /// spark任务指标数据
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkMonitorMetrics")]
        public SparkMonitorMetrics SparkMonitorMetrics{ get; set; }

        /// <summary>
        /// presto任务指标数据
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrestoMonitorMetrics")]
        public PrestoMonitorMetrics PrestoMonitorMetrics{ get; set; }

        /// <summary>
        /// 结果文件格式：默认为csv
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultFormat")]
        public string ResultFormat{ get; set; }

        /// <summary>
        /// 引擎类型，SparkSQL：SparkSQL 引擎；SparkBatch：Spark作业引擎；PrestoSQL：Presto引擎
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineTypeDetail")]
        public string EngineTypeDetail{ get; set; }

        /// <summary>
        /// spark引擎资源组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// 任务执行耗时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobTimeSum")]
        public long? JobTimeSum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "DataAmount", this.DataAmount);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "UsedTime", this.UsedTime);
            this.SetParamSimple(map, prefix + "OutputPath", this.OutputPath);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "SQLType", this.SQLType);
            this.SetParamSimple(map, prefix + "SQL", this.SQL);
            this.SetParamSimple(map, prefix + "ResultExpired", this.ResultExpired);
            this.SetParamSimple(map, prefix + "RowAffectInfo", this.RowAffectInfo);
            this.SetParamSimple(map, prefix + "DataSet", this.DataSet);
            this.SetParamSimple(map, prefix + "Error", this.Error);
            this.SetParamSimple(map, prefix + "Percentage", this.Percentage);
            this.SetParamSimple(map, prefix + "OutputMessage", this.OutputMessage);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "ProgressDetail", this.ProgressDetail);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "DataEngineId", this.DataEngineId);
            this.SetParamSimple(map, prefix + "OperateUin", this.OperateUin);
            this.SetParamSimple(map, prefix + "DataEngineName", this.DataEngineName);
            this.SetParamSimple(map, prefix + "InputType", this.InputType);
            this.SetParamSimple(map, prefix + "InputConf", this.InputConf);
            this.SetParamSimple(map, prefix + "DataNumber", this.DataNumber);
            this.SetParamSimple(map, prefix + "CanDownload", this.CanDownload);
            this.SetParamSimple(map, prefix + "UserAlias", this.UserAlias);
            this.SetParamSimple(map, prefix + "SparkJobName", this.SparkJobName);
            this.SetParamSimple(map, prefix + "SparkJobId", this.SparkJobId);
            this.SetParamSimple(map, prefix + "SparkJobFile", this.SparkJobFile);
            this.SetParamSimple(map, prefix + "UiUrl", this.UiUrl);
            this.SetParamSimple(map, prefix + "TotalTime", this.TotalTime);
            this.SetParamSimple(map, prefix + "CmdArgs", this.CmdArgs);
            this.SetParamSimple(map, prefix + "ImageVersion", this.ImageVersion);
            this.SetParamSimple(map, prefix + "DriverSize", this.DriverSize);
            this.SetParamSimple(map, prefix + "ExecutorSize", this.ExecutorSize);
            this.SetParamSimple(map, prefix + "ExecutorNums", this.ExecutorNums);
            this.SetParamSimple(map, prefix + "ExecutorMaxNumbers", this.ExecutorMaxNumbers);
            this.SetParamObj(map, prefix + "CommonMetrics.", this.CommonMetrics);
            this.SetParamObj(map, prefix + "SparkMonitorMetrics.", this.SparkMonitorMetrics);
            this.SetParamObj(map, prefix + "PrestoMonitorMetrics.", this.PrestoMonitorMetrics);
            this.SetParamSimple(map, prefix + "ResultFormat", this.ResultFormat);
            this.SetParamSimple(map, prefix + "EngineTypeDetail", this.EngineTypeDetail);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamSimple(map, prefix + "JobTimeSum", this.JobTimeSum);
        }
    }
}

