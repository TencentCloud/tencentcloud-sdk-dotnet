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

namespace TencentCloud.Ame.V20190916.Models
{
    using System.Collections.Generic;

    public class Package : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 订单id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// 曲库包名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 授权地区-global: 全球  CN: 中国
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedArea")]
        public string AuthorizedArea{ get; set; }

        /// <summary>
        /// 授权次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedLimit")]
        public long? AuthorizedLimit{ get; set; }

        /// <summary>
        /// 套餐有效期，单位:天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TermOfValidity")]
        public long? TermOfValidity{ get; set; }

        /// <summary>
        /// 0:不可商业化；1:可商业化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Commercial")]
        public long? Commercial{ get; set; }

        /// <summary>
        /// 套餐价格，单位：元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackagePrice")]
        public float? PackagePrice{ get; set; }

        /// <summary>
        /// 生效开始时间,格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectTime")]
        public string EffectTime{ get; set; }

        /// <summary>
        /// 生效结束时间,格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// 剩余授权次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedCount")]
        public long? UsedCount{ get; set; }

        /// <summary>
        /// 曲库包用途信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseRanges")]
        public UseRange[] UseRanges{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "AuthorizedArea", this.AuthorizedArea);
            this.SetParamSimple(map, prefix + "AuthorizedLimit", this.AuthorizedLimit);
            this.SetParamSimple(map, prefix + "TermOfValidity", this.TermOfValidity);
            this.SetParamSimple(map, prefix + "Commercial", this.Commercial);
            this.SetParamSimple(map, prefix + "PackagePrice", this.PackagePrice);
            this.SetParamSimple(map, prefix + "EffectTime", this.EffectTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "UsedCount", this.UsedCount);
            this.SetParamArrayObj(map, prefix + "UseRanges.", this.UseRanges);
        }
    }
}

