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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class InferenceServiceMonitorRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 推理服务 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// 指标名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// 详细推理服务监控数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferenceServiceMonitorItems")]
        public InferenceServiceMonitorItem[] InferenceServiceMonitorItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamArrayObj(map, prefix + "InferenceServiceMonitorItems.", this.InferenceServiceMonitorItems);
        }
    }
}

