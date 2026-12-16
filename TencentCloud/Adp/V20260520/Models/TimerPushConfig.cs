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

    public class TimerPushConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>枚举值:<br>| uint | 描述 |<br>| --- | --- |<br>| 0 |  |<br>| 1 | 不推送 |<br>| 2 | 微信公众号 |<br>| 3 | 企业微信 AI 机器人 |<br>| 4 | 企业微信 webhook 推送机器人 |<br>| 5 | 钉钉机器人 |<br>| 6 | 飞书机器人 |</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PushChannel")]
        public long? PushChannel{ get; set; }

        /// <summary>
        /// <p>推送会话ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PushTargetId")]
        public string PushTargetId{ get; set; }

        /// <summary>
        /// <p>枚举值:<br>| uint | 描述 |<br>| --- | --- |<br>| 0 |  |<br>| 1 | 用户 (微信公众号 openid) |<br>| 2 | 群聊 (企微机器人 chat_id) |</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PushTargetType")]
        public long? PushTargetType{ get; set; }

        /// <summary>
        /// <p>推送webhook的url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PushWebhookUrl")]
        public string PushWebhookUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PushChannel", this.PushChannel);
            this.SetParamSimple(map, prefix + "PushTargetId", this.PushTargetId);
            this.SetParamSimple(map, prefix + "PushTargetType", this.PushTargetType);
            this.SetParamSimple(map, prefix + "PushWebhookUrl", this.PushWebhookUrl);
        }
    }
}

