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

namespace TencentCloud.Asr.V20190614.Models
{
    using System.Collections.Generic;

    public class VoicePrintEnrollRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>音频格式 0: pcm, 1: wav</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceFormat")]
        public long? VoiceFormat{ get; set; }

        /// <summary>
        /// <p>音频采样率，目前支持16000，单位：Hz，必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleRate")]
        public long? SampleRate{ get; set; }

        /// <summary>
        /// <p>音频数据, base64 编码, 音频时长不能超过30s，数据大小不超过2M</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public string Data{ get; set; }

        /// <summary>
        /// <p>说话人昵称  不超过32字节</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerNick")]
        public string SpeakerNick{ get; set; }

        /// <summary>
        /// <p>分组id, 仅支持大小写字母和下划线的组合，不超过128个字符</p><p><strong>注意：</strong></p><ul><li><p>一个group最多可容纳20个说话人ID</p></li><li><p>group主要用在声纹1：N比对场景</p></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>声纹cos url 注意:仅支持腾讯云cos url 地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioUrl")]
        public string AudioUrl{ get; set; }

        /// <summary>
        /// <p>是否对注册/更新的音频做质量检测。开启后使用质检专用引擎提取特征，对音频进行多说话人、信噪比、截幅等检查，不合格返回对应错误码；关闭时不做这些检查，沿用常规注册流。默认false</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualityCheck")]
        public bool? QualityCheck{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VoiceFormat", this.VoiceFormat);
            this.SetParamSimple(map, prefix + "SampleRate", this.SampleRate);
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamSimple(map, prefix + "SpeakerNick", this.SpeakerNick);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "AudioUrl", this.AudioUrl);
            this.SetParamSimple(map, prefix + "QualityCheck", this.QualityCheck);
        }
    }
}

