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

namespace TencentCloud.Vms.V20200902.Models
{
    using System.Collections.Generic;

    public class SendTtsVoiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模板 ID，在控制台审核通过的模板 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// 被叫手机号码，采用 e.164 标准，格式为+[国家或地区码][用户号码]。
        /// 例如：+8613711112222， 其中前面有一个+号 ，86为国家码，13711112222为手机号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalledNumber")]
        public string CalledNumber{ get; set; }

        /// <summary>
        /// 在[语音控制台](https://console.cloud.tencent.com/vms)添加应用后生成的实际SdkAppid，示例如1400006666。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceSdkAppid")]
        public string VoiceSdkAppid{ get; set; }

        /// <summary>
        /// 模板参数，若模板没有参数，请提供为空数组。
        /// 注：语音消息的内容长度不超过350字。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateParamSet")]
        public string[] TemplateParamSet{ get; set; }

        /// <summary>
        /// 播放次数，可选，最多3次，默认2次。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlayTimes")]
        public ulong? PlayTimes{ get; set; }

        /// <summary>
        /// 用户的 session 内容，腾讯 server 回包中会原样返回。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionContext")]
        public string SessionContext{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "CalledNumber", this.CalledNumber);
            this.SetParamSimple(map, prefix + "VoiceSdkAppid", this.VoiceSdkAppid);
            this.SetParamArraySimple(map, prefix + "TemplateParamSet.", this.TemplateParamSet);
            this.SetParamSimple(map, prefix + "PlayTimes", this.PlayTimes);
            this.SetParamSimple(map, prefix + "SessionContext", this.SessionContext);
        }
    }
}

