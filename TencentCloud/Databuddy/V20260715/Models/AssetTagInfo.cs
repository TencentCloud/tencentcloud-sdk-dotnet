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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AssetTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 标签ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public string TagId{ get; set; }

        /// <summary>
        /// 标签名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// 标签值ID，属性标签可为0；TagType=4时非必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueId")]
        public string TagValueId{ get; set; }

        /// <summary>
        /// 标签值；TagType=4时非必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValue")]
        public string TagValue{ get; set; }

        /// <summary>
        /// 标签是否已被删除（true=已删除，前端可据此置灰展示）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeleted")]
        public bool? IsDeleted{ get; set; }

        /// <summary>
        /// 标签类型；枚举值：1-治理标签，2-自定义标签，3-属性标签，4-脱敏标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "TagValueId", this.TagValueId);
            this.SetParamSimple(map, prefix + "TagValue", this.TagValue);
            this.SetParamSimple(map, prefix + "IsDeleted", this.IsDeleted);
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}

