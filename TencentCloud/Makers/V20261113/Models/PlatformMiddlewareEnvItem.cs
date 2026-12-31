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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class PlatformMiddlewareEnvItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>变量名，1–63 位字母、数字、下划线，且不能以数字开头。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>变量值。明文必填且非空；加密变量新建时必填，更新时可省略或留空以沿用原密文。单个值最多 5 KB（UTF-8 字节）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// <p>是否加密存储。创建后不可修改，需删除后按新类型重建。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSecret")]
        public bool? IsSecret{ get; set; }

        /// <summary>
        /// <p>加密变量改名时填原来的变量名，用于沿用原密文。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceKey")]
        public string SourceKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "IsSecret", this.IsSecret);
            this.SetParamSimple(map, prefix + "SourceKey", this.SourceKey);
        }
    }
}

