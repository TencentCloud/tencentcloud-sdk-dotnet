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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class UsedDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 流量包唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPackageId")]
        public string TrafficPackageId{ get; set; }

        /// <summary>
        /// 流量包名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPackageName")]
        public string TrafficPackageName{ get; set; }

        /// <summary>
        /// 流量包总量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalAmount")]
        public TrafficFlow TotalAmount{ get; set; }

        /// <summary>
        /// 本次抵扣
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deduction")]
        public TrafficFlow Deduction{ get; set; }

        /// <summary>
        /// 本次抵扣后剩余量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainingAmount")]
        public TrafficFlow RemainingAmount{ get; set; }

        /// <summary>
        /// 抵扣时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// 资源类型。可选值: EIP, BWP, LB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// 资源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 资源名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// 流量包到期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deadline")]
        public string Deadline{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TrafficPackageId", this.TrafficPackageId);
            this.SetParamSimple(map, prefix + "TrafficPackageName", this.TrafficPackageName);
            this.SetParamObj(map, prefix + "TotalAmount.", this.TotalAmount);
            this.SetParamObj(map, prefix + "Deduction.", this.Deduction);
            this.SetParamObj(map, prefix + "RemainingAmount.", this.RemainingAmount);
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "Deadline", this.Deadline);
        }
    }
}

