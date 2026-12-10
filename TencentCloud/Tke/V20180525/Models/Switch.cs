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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class Switch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 审计开关的详细信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audit")]
        public SwitchInfo Audit{ get; set; }

        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 事件开关的详细信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Event")]
        public SwitchInfo Event{ get; set; }

        /// <summary>
        /// 普通日志的详细信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Log")]
        public SwitchInfo Log{ get; set; }

        /// <summary>
        /// master 日志详细信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterLog")]
        public SwitchInfo MasterLog{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Audit.", this.Audit);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamObj(map, prefix + "Event.", this.Event);
            this.SetParamObj(map, prefix + "Log.", this.Log);
            this.SetParamObj(map, prefix + "MasterLog.", this.MasterLog);
        }
    }
}

