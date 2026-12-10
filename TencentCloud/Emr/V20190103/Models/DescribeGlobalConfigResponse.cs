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

    public class DescribeGlobalConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否开启了资源调度功能
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableResourceSchedule")]
        public bool? EnableResourceSchedule{ get; set; }

        /// <summary>
        /// 当前生效的资源调度器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveScheduler")]
        public string ActiveScheduler{ get; set; }

        /// <summary>
        /// 公平调度器的信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapacityGlobalConfig")]
        public CapacityGlobalConfig CapacityGlobalConfig{ get; set; }

        /// <summary>
        /// 容量调度器的信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FairGlobalConfig")]
        public FairGlobalConfig FairGlobalConfig{ get; set; }

        /// <summary>
        /// 最新的资源调度器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scheduler")]
        public string Scheduler{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnableResourceSchedule", this.EnableResourceSchedule);
            this.SetParamSimple(map, prefix + "ActiveScheduler", this.ActiveScheduler);
            this.SetParamObj(map, prefix + "CapacityGlobalConfig.", this.CapacityGlobalConfig);
            this.SetParamObj(map, prefix + "FairGlobalConfig.", this.FairGlobalConfig);
            this.SetParamSimple(map, prefix + "Scheduler", this.Scheduler);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

