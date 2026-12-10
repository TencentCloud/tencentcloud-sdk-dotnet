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

    public class ProductQuota : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品配额ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaId")]
        public string QuotaId{ get; set; }

        /// <summary>
        /// 产品配额名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaName")]
        public string QuotaName{ get; set; }

        /// <summary>
        /// 产品当前配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCurrent")]
        public long? QuotaCurrent{ get; set; }

        /// <summary>
        /// 产品配额上限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public long? QuotaLimit{ get; set; }

        /// <summary>
        /// 产品配额是否有地域属性
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaRegion")]
        public bool? QuotaRegion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "QuotaId", this.QuotaId);
            this.SetParamSimple(map, prefix + "QuotaName", this.QuotaName);
            this.SetParamSimple(map, prefix + "QuotaCurrent", this.QuotaCurrent);
            this.SetParamSimple(map, prefix + "QuotaLimit", this.QuotaLimit);
            this.SetParamSimple(map, prefix + "QuotaRegion", this.QuotaRegion);
        }
    }
}

