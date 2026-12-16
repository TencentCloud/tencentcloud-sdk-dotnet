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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class AddShellScriptTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>执行脚本的节点UUID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostUUIDList")]
        public string[] HostUUIDList{ get; set; }

        /// <summary>
        /// <p>任务名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTaskName")]
        public string CustomTaskName{ get; set; }

        /// <summary>
        /// <p>脚本描述信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShellFileList")]
        public PreExecuteFileSettings[] ShellFileList{ get; set; }

        /// <summary>
        /// <p>单节点的任务超时时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOut")]
        public long? TimeOut{ get; set; }

        /// <summary>
        /// <p>周期任务设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cycle")]
        public Cycle Cycle{ get; set; }

        /// <summary>
        /// <p>周期开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartDate")]
        public string StartDate{ get; set; }

        /// <summary>
        /// <p>周期结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndDate")]
        public string EndDate{ get; set; }

        /// <summary>
        /// <p>周期任务/单次任务</p><p>枚举值：</p><ul><li>0： 单次任务</li><li>1： 周期任务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecuteType")]
        public long? ExecuteType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "HostUUIDList.", this.HostUUIDList);
            this.SetParamSimple(map, prefix + "CustomTaskName", this.CustomTaskName);
            this.SetParamArrayObj(map, prefix + "ShellFileList.", this.ShellFileList);
            this.SetParamSimple(map, prefix + "TimeOut", this.TimeOut);
            this.SetParamObj(map, prefix + "Cycle.", this.Cycle);
            this.SetParamSimple(map, prefix + "StartDate", this.StartDate);
            this.SetParamSimple(map, prefix + "EndDate", this.EndDate);
            this.SetParamSimple(map, prefix + "ExecuteType", this.ExecuteType);
        }
    }
}

