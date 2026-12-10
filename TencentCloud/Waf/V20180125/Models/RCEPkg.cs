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

    public class RCEPkg : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceIds")]
        public string ResourceIds{ get; set; }

        /// <summary>
        /// 状态，0表示关闭，1表示开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public long? Region{ get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 申请数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireNum")]
        public long? InquireNum{ get; set; }

        /// <summary>
        /// 使用数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedNum")]
        public long? UsedNum{ get; set; }

        /// <summary>
        /// 续费标识，0表示手动续费，1表示自动续费，2表示到期不续
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public ulong? RenewFlag{ get; set; }

        /// <summary>
        /// 计费项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingItem")]
        public string BillingItem{ get; set; }

        /// <summary>
        /// 弹性开关。0表示关闭，1表示开启。没有弹性资源时为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticMode")]
        public long? ElasticMode{ get; set; }

        /// <summary>
        /// 弹性QPS上限，单位QPS。合法区间为10000到300000。开关关闭时仍保留上次设置的上限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticBilling")]
        public long? ElasticBilling{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceIds", this.ResourceIds);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "InquireNum", this.InquireNum);
            this.SetParamSimple(map, prefix + "UsedNum", this.UsedNum);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "BillingItem", this.BillingItem);
            this.SetParamSimple(map, prefix + "ElasticMode", this.ElasticMode);
            this.SetParamSimple(map, prefix + "ElasticBilling", this.ElasticBilling);
        }
    }
}

