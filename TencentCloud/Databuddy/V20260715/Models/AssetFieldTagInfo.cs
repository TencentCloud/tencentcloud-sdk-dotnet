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

    public class AssetFieldTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 标签ID；特殊值：-1表示清除标记，服务端清除该FieldName下所有字段标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public long? TagId{ get; set; }

        /// <summary>
        /// 标签名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// 标签类型；枚举值：1-治理标签，2-自定义标签，3-属性标签，4-脱敏标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// 字段名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldName")]
        public string FieldName{ get; set; }

        /// <summary>
        /// 字段类型，如string、int等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldType")]
        public string FieldType{ get; set; }

        /// <summary>
        /// 标签值ID；属性标签可为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueId")]
        public long? TagValueId{ get; set; }

        /// <summary>
        /// 标签值；非脱敏标签必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValue")]
        public string TagValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "FieldName", this.FieldName);
            this.SetParamSimple(map, prefix + "FieldType", this.FieldType);
            this.SetParamSimple(map, prefix + "TagValueId", this.TagValueId);
            this.SetParamSimple(map, prefix + "TagValue", this.TagValue);
        }
    }
}

