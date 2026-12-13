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

namespace TencentCloud.Captcha.V20190722.Models
{
    using System.Collections.Generic;

    public class DescribeCaptchaAppIdInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>界面风格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemeColor")]
        public string SchemeColor{ get; set; }

        /// <summary>
        /// <p>语言</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public long? Language{ get; set; }

        /// <summary>
        /// <p>场景</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public long? SceneType{ get; set; }

        /// <summary>
        /// <p>防控风险等级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvilInterceptGrade")]
        public long? EvilInterceptGrade{ get; set; }

        /// <summary>
        /// <p>智能验证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartVerify")]
        public long? SmartVerify{ get; set; }

        /// <summary>
        /// <p>智能引擎</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartEngine")]
        public long? SmartEngine{ get; set; }

        /// <summary>
        /// <p>验证码类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapType")]
        public long? CapType{ get; set; }

        /// <summary>
        /// <p>应用名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// <p>域名限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainLimit")]
        public string DomainLimit{ get; set; }

        /// <summary>
        /// <p>邮件告警</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailAlarm")]
        public string[] MailAlarm{ get; set; }

        /// <summary>
        /// <p>流量控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficThreshold")]
        public long? TrafficThreshold{ get; set; }

        /// <summary>
        /// <p>加密key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptKey")]
        public string EncryptKey{ get; set; }

        /// <summary>
        /// <p>是否全屏</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopFullScreen")]
        public long? TopFullScreen{ get; set; }

        /// <summary>
        /// <p>成功返回0 其它失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptchaCode")]
        public long? CaptchaCode{ get; set; }

        /// <summary>
        /// <p>返回操作信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptchaMsg")]
        public string CaptchaMsg{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SchemeColor", this.SchemeColor);
            this.SetParamSimple(map, prefix + "Language", this.Language);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "EvilInterceptGrade", this.EvilInterceptGrade);
            this.SetParamSimple(map, prefix + "SmartVerify", this.SmartVerify);
            this.SetParamSimple(map, prefix + "SmartEngine", this.SmartEngine);
            this.SetParamSimple(map, prefix + "CapType", this.CapType);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "DomainLimit", this.DomainLimit);
            this.SetParamArraySimple(map, prefix + "MailAlarm.", this.MailAlarm);
            this.SetParamSimple(map, prefix + "TrafficThreshold", this.TrafficThreshold);
            this.SetParamSimple(map, prefix + "EncryptKey", this.EncryptKey);
            this.SetParamSimple(map, prefix + "TopFullScreen", this.TopFullScreen);
            this.SetParamSimple(map, prefix + "CaptchaCode", this.CaptchaCode);
            this.SetParamSimple(map, prefix + "CaptchaMsg", this.CaptchaMsg);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

