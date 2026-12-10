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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class AICallInteractionRound : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>本轮对话的唯一标识 Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoundId")]
        public string RoundId{ get; set; }

        /// <summary>
        /// <p>轮次</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoundIndex")]
        public long? RoundIndex{ get; set; }

        /// <summary>
        /// <p>本轮命中的普通标签列表（TagType 为 1），json 序列化后的字符串。数组元素含 TagName（标签名）、TagValue（标签值）、TagType（标签类型，1 表示普通标签）三个字段；无标签时为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }

        /// <summary>
        /// <p>本轮涉及到的消息内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Messages")]
        public AIRoundMessage[] Messages{ get; set; }

        /// <summary>
        /// <p>本轮对话在画布中经过的节点路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Paths")]
        public AIRoundPath[] Paths{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoundId", this.RoundId);
            this.SetParamSimple(map, prefix + "RoundIndex", this.RoundIndex);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
            this.SetParamArrayObj(map, prefix + "Messages.", this.Messages);
            this.SetParamArrayObj(map, prefix + "Paths.", this.Paths);
        }
    }
}

