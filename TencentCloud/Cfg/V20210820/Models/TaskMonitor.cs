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

namespace TencentCloud.Cfg.V20210820.Models
{
    using System.Collections.Generic;

    public class TaskMonitor : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 演练监控指标ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskMonitorId")]
        public long? TaskMonitorId{ get; set; }

        /// <summary>
        /// 监控指标ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricId")]
        public ulong? MetricId{ get; set; }

        /// <summary>
        /// 监控指标对象类型ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskMonitorObjectTypeId")]
        public long? TaskMonitorObjectTypeId{ get; set; }

        /// <summary>
        /// 指标名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// 实例ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancesIds")]
        public string[] InstancesIds{ get; set; }

        /// <summary>
        /// 中文指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricChineseName")]
        public string MetricChineseName{ get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskMonitorId", this.TaskMonitorId);
            this.SetParamSimple(map, prefix + "MetricId", this.MetricId);
            this.SetParamSimple(map, prefix + "TaskMonitorObjectTypeId", this.TaskMonitorObjectTypeId);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamArraySimple(map, prefix + "InstancesIds.", this.InstancesIds);
            this.SetParamSimple(map, prefix + "MetricChineseName", this.MetricChineseName);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
        }
    }
}

