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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class RunJobDescription : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>作业Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// <p>运行类型，1：启动，2：恢复</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunType")]
        public long? RunType{ get; set; }

        /// <summary>
        /// <p>兼容旧版 SQL 类型作业启动参数：指定数据源消费起始时间点（建议传值）<br>保证参数为 LATEST、EARLIEST、T+Timestamp （例:T1557394288000）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartMode")]
        public string StartMode{ get; set; }

        /// <summary>
        /// <p>当前作业的某个版本<br>（不传默认为非草稿的作业版本）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobConfigVersion")]
        public ulong? JobConfigVersion{ get; set; }

        /// <summary>
        /// <p>Savepoint路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SavepointPath")]
        public string SavepointPath{ get; set; }

        /// <summary>
        /// <p>Savepoint的Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SavepointId")]
        public string SavepointId{ get; set; }

        /// <summary>
        /// <p>使用历史版本系统依赖</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseOldSystemConnector")]
        public bool? UseOldSystemConnector{ get; set; }

        /// <summary>
        /// <p>自定义时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTimestamp")]
        public long? CustomTimestamp{ get; set; }

        /// <summary>
        /// <p>timestamp; latest-offset;  earliest-offset; 任选一种</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaScanMode")]
        public string KafkaScanMode{ get; set; }

        /// <summary>
        /// <p>变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuntimeVars")]
        public RuntimeVar[] RuntimeVars{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "RunType", this.RunType);
            this.SetParamSimple(map, prefix + "StartMode", this.StartMode);
            this.SetParamSimple(map, prefix + "JobConfigVersion", this.JobConfigVersion);
            this.SetParamSimple(map, prefix + "SavepointPath", this.SavepointPath);
            this.SetParamSimple(map, prefix + "SavepointId", this.SavepointId);
            this.SetParamSimple(map, prefix + "UseOldSystemConnector", this.UseOldSystemConnector);
            this.SetParamSimple(map, prefix + "CustomTimestamp", this.CustomTimestamp);
            this.SetParamSimple(map, prefix + "KafkaScanMode", this.KafkaScanMode);
            this.SetParamArrayObj(map, prefix + "RuntimeVars.", this.RuntimeVars);
        }
    }
}

