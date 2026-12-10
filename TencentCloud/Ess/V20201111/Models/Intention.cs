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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class Intention : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>视频认证类型，支持以下类型</p><ul><li>1 : 问答模式</li><li>2 : 点头模式</li></ul><p>注: <code>视频认证为白名单功能，使用前请联系对接的客户经理沟通。</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentionType")]
        public long? IntentionType{ get; set; }

        /// <summary>
        /// <p>意愿核身语音问答模式（即语音播报+语音回答）使用的文案，包括：系统语音播报的文本、需要核验的标准文本。支持传入1～9轮问答，最多为9轮。注：<code>选择问答模式时，此字段可不传，不传则使用默认语音文本：请问，您是否同意签署本协议？可语音回复“同意”或“不同意”。</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentionQuestions")]
        public IntentionQuestion[] IntentionQuestions{ get; set; }

        /// <summary>
        /// <p>意愿核身（点头确认模式）使用的文案，若未使用意愿核身（点头确认模式），则该字段无需传入。支持传入1～9轮点头确认文本，最多支持9轮。注：<code>选择点头模式时，此字段可不传，不传则使用默认语音文本：请问，您是否同意签署本协议？可点头同意。</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentionActions")]
        public IntentionAction[] IntentionActions{ get; set; }

        /// <summary>
        /// <p>视频核身相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleIdConfig")]
        public RuleIdConfig RuleIdConfig{ get; set; }

        /// <summary>
        /// <p>视频核身认证失败次数上限</p><p>取值范围：[1, 10]</p><p>默认值：5</p><p>&lt;1（含 0、负数）或 &gt;10 → 回落默认 5，不报错</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoVerifyTimesLimit")]
        public ulong? VideoVerifyTimesLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IntentionType", this.IntentionType);
            this.SetParamArrayObj(map, prefix + "IntentionQuestions.", this.IntentionQuestions);
            this.SetParamArrayObj(map, prefix + "IntentionActions.", this.IntentionActions);
            this.SetParamObj(map, prefix + "RuleIdConfig.", this.RuleIdConfig);
            this.SetParamSimple(map, prefix + "VideoVerifyTimesLimit", this.VideoVerifyTimesLimit);
        }
    }
}

