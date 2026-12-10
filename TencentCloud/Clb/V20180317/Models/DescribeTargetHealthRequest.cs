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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class DescribeTargetHealthRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>要查询的负载均衡实例ID列表。数组大小最大支持30。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerIds")]
        public string[] LoadBalancerIds{ get; set; }

        /// <summary>
        /// <p>要查询的监听器ID列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerIds")]
        public string[] ListenerIds{ get; set; }

        /// <summary>
        /// <p>要查询的转发规则ID列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationIds")]
        public string[] LocationIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "LoadBalancerIds.", this.LoadBalancerIds);
            this.SetParamArraySimple(map, prefix + "ListenerIds.", this.ListenerIds);
            this.SetParamArraySimple(map, prefix + "LocationIds.", this.LocationIds);
        }
    }
}

