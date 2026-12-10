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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class PluginOperation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否允许外部调用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowExternalAccess")]
        public bool? AllowExternalAccess{ get; set; }

        /// <summary>
        /// <p>计费类型。</p><p>枚举值：</p><ul><li>0：免费</li><li>1：公测</li><li>2：官方收费</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingType")]
        public long? BillingType{ get; set; }

        /// <summary>
        /// 插件分类标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryKey")]
        public string CategoryKey{ get; set; }

        /// <summary>
        /// 插件概述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Introduction")]
        public string Introduction{ get; set; }

        /// <summary>
        /// 是否精选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRecommended")]
        public bool? IsRecommended{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllowExternalAccess", this.AllowExternalAccess);
            this.SetParamSimple(map, prefix + "BillingType", this.BillingType);
            this.SetParamSimple(map, prefix + "CategoryKey", this.CategoryKey);
            this.SetParamSimple(map, prefix + "Introduction", this.Introduction);
            this.SetParamSimple(map, prefix + "IsRecommended", this.IsRecommended);
        }
    }
}

