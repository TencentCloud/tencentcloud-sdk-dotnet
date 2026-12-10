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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeObjectsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 支持的过滤器:	ObjectId: clb实例ID	VIP: clb实例的公网IP	InstanceId: waf实例ID	Domain: 精准域名	Status: waf防护开关状态: 0关闭，1开启	ClsStatus: waf日志开关: 0关闭，1开启   
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public FiltersItemNew[] Filters{ get; set; }

        /// <summary>
        /// 排序方式，支持asc或者desc
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// 根据哪个字段排序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("By")]
        public string By{ get; set; }

        /// <summary>
        /// 集团成员列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberAppIdList")]
        public ulong?[] MemberAppIdList{ get; set; }

        /// <summary>
        /// 1代表跨账号情况，0代表单账号情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCrossAccount")]
        public long? IsCrossAccount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "By", this.By);
            this.SetParamArraySimple(map, prefix + "MemberAppIdList.", this.MemberAppIdList);
            this.SetParamSimple(map, prefix + "IsCrossAccount", this.IsCrossAccount);
        }
    }
}

