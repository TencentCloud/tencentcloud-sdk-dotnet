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

namespace TencentCloud.Tdai.V20250717.Models
{
    using System.Collections.Generic;

    public class CreateChatCompletionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输入内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputContent")]
        public string InputContent{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>对话窗口ID，空值表示新的会话</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChatId")]
        public string ChatId{ get; set; }

        /// <summary>
        /// <p>是否隐藏</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHidden")]
        public bool? IsHidden{ get; set; }

        /// <summary>
        /// <p>是否隐藏会话</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsChatHidden")]
        public bool? IsChatHidden{ get; set; }

        /// <summary>
        /// <p>传递图片附件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attachments")]
        public Attachments[] Attachments{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InputContent", this.InputContent);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ChatId", this.ChatId);
            this.SetParamSimple(map, prefix + "IsHidden", this.IsHidden);
            this.SetParamSimple(map, prefix + "IsChatHidden", this.IsChatHidden);
            this.SetParamArrayObj(map, prefix + "Attachments.", this.Attachments);
        }
    }
}

