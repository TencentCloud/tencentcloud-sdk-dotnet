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

namespace TencentCloud.Smh.V20210712.Models
{
    using System.Collections.Generic;

    public class ModifyLibraryRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>媒体库 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LibraryId")]
        public string LibraryId{ get; set; }

        /// <summary>
        /// <p>媒体库名称，最多 50 个字符。如不传则不修改。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>备注，最多 250 个字符。如不传则不修改。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>媒体库配置项，部分参数在新建后不可更改，且仅修改传入的参数。如不传该参数则不修改任何配置项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LibraryExtension")]
        public LibraryExtension LibraryExtension{ get; set; }

        /// <summary>
        /// <p>媒体库标签列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ResourceTag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LibraryId", this.LibraryId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamObj(map, prefix + "LibraryExtension.", this.LibraryExtension);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

