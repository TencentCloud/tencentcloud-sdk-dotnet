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

    public class UpdateTrafficMirrorAllFilterRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>流量镜像实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMirrorId")]
        public string TrafficMirrorId{ get; set; }

        /// <summary>
        /// <p>流量镜像采集方向</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public string Direction{ get; set; }

        /// <summary>
        /// <p>流量镜像采集对象</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectorSrcs")]
        public string[] CollectorSrcs{ get; set; }

        /// <summary>
        /// <p>流量镜像需要过滤的natgw实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatId")]
        public string NatId{ get; set; }

        /// <summary>
        /// <p>流量镜像需要过滤的五元组规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectorNormalFilters")]
        public TrafficMirrorFilter[] CollectorNormalFilters{ get; set; }

        /// <summary>
        /// <p>流量镜像入站过滤规则。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IngressFilterRules")]
        public TrafficMirrorFilter[] IngressFilterRules{ get; set; }

        /// <summary>
        /// <p>流量镜像出站过滤规则。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EgressFilterRules")]
        public TrafficMirrorFilter[] EgressFilterRules{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TrafficMirrorId", this.TrafficMirrorId);
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamArraySimple(map, prefix + "CollectorSrcs.", this.CollectorSrcs);
            this.SetParamSimple(map, prefix + "NatId", this.NatId);
            this.SetParamArrayObj(map, prefix + "CollectorNormalFilters.", this.CollectorNormalFilters);
            this.SetParamArrayObj(map, prefix + "IngressFilterRules.", this.IngressFilterRules);
            this.SetParamArrayObj(map, prefix + "EgressFilterRules.", this.EgressFilterRules);
        }
    }
}

