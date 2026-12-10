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

namespace TencentCloud.Tbp.V20190311.Models
{
    using System.Collections.Generic;

    public class Group : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 消息类型参考互联网MIME类型标准，当前仅支持"text/plain"。	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }

        /// <summary>
        /// 返回内容以链接形式提供。	
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// 普通文本。	
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Content", this.Content);
        }
    }
}

