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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class MessageEventMessage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文本内容</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>Token用量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenUsage")]
        public TokenUsage TokenUsage{ get; set; }

        /// <summary>
        /// <p>用户消息的有序内容块列表，包含文本和附件。</p><p>按顺序渲染各内容块；Type 为 TEXT 时显示 Text，为 ATTACHMENT 时可根据 FileName 和 ArtifactId 显示附件控件。有内容块时避免重复渲染 Content；内容块缺省时回退显示 Content。旧消息只有文件名时不能从文本推断附件 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentBlockSet")]
        public MessageEventContentBlock[] ContentBlockSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamObj(map, prefix + "TokenUsage.", this.TokenUsage);
            this.SetParamArrayObj(map, prefix + "ContentBlockSet.", this.ContentBlockSet);
        }
    }
}

