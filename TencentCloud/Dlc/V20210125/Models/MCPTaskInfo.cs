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

    public class MCPTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>BatchId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchId")]
        public string BatchId{ get; set; }

        /// <summary>
        /// <p>状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// <p>任务类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>任务类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskKind")]
        public string TaskKind{ get; set; }

        /// <summary>
        /// <p>引擎详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineTypeDetail")]
        public string EngineTypeDetail{ get; set; }

        /// <summary>
        /// <p>SQL 类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLType")]
        public string SQLType{ get; set; }

        /// <summary>
        /// <p>SQL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQL")]
        public string SQL{ get; set; }

        /// <summary>
        /// <p>是否截断</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSQLCutOff")]
        public bool? IsSQLCutOff{ get; set; }

        /// <summary>
        /// <p>数据库名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// <p>引擎 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineId")]
        public string DataEngineId{ get; set; }

        /// <summary>
        /// <p>资源组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// <p>JobId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkJobId")]
        public string SparkJobId{ get; set; }

        /// <summary>
        /// <p>Job 名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkJobName")]
        public string SparkJobName{ get; set; }

        /// <summary>
        /// <p>操作人 Uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateUin")]
        public string OperateUin{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>引擎耗时</p><p>单位：毫秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedTime")]
        public long? UsedTime{ get; set; }

        /// <summary>
        /// <p>执行总耗时</p><p>单位：毫秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTime")]
        public long? TotalTime{ get; set; }

        /// <summary>
        /// <p>进度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public long? Progress{ get; set; }

        /// <summary>
        /// <p>输出信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputMessage")]
        public string OutputMessage{ get; set; }

        /// <summary>
        /// <p>结果集</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSet")]
        public string DataSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "BatchId", this.BatchId);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "TaskKind", this.TaskKind);
            this.SetParamSimple(map, prefix + "EngineTypeDetail", this.EngineTypeDetail);
            this.SetParamSimple(map, prefix + "SQLType", this.SQLType);
            this.SetParamSimple(map, prefix + "SQL", this.SQL);
            this.SetParamSimple(map, prefix + "IsSQLCutOff", this.IsSQLCutOff);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "DataEngineId", this.DataEngineId);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamSimple(map, prefix + "SparkJobId", this.SparkJobId);
            this.SetParamSimple(map, prefix + "SparkJobName", this.SparkJobName);
            this.SetParamSimple(map, prefix + "OperateUin", this.OperateUin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "UsedTime", this.UsedTime);
            this.SetParamSimple(map, prefix + "TotalTime", this.TotalTime);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "OutputMessage", this.OutputMessage);
            this.SetParamSimple(map, prefix + "DataSet", this.DataSet);
        }
    }
}

