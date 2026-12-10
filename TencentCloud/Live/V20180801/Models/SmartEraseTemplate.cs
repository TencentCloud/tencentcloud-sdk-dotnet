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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class SmartEraseTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public ulong? TemplateId{ get; set; }

        /// <summary>
        /// <p>模板名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>模板描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>擦除类型，如&quot;illegal audio|illegal image|logo|privacy protection 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>关联的审核模板id, 表audio_conf 。</p><p>取值为DescribeAuditTemplates接口返回的AuditTemplates里面的TemplateId字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditConfId")]
        public ulong? AuditConfId{ get; set; }

        /// <summary>
        /// <p>天御图片审核策略BizType  Image 。</p><p>取值为DescribeAuditTemplates返回的SceneInfos下BizInfos里面的对应的StrategyType为&quot;Image&quot;的BizType值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBizType")]
        public string ImageBizType{ get; set; }

        /// <summary>
        /// <p>天御音频审核策略BizType  ShortAudio 。</p><p>取值为DescribeAuditTemplates返回的SceneInfos下BizInfos里面的对应的StrategyType为&quot;ShortAudio&quot;的BizType值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioBizType")]
        public string AudioBizType{ get; set; }

        /// <summary>
        /// <p>天御音频文本审核策略BizType  ShortAudio 。</p><p>取值为DescribeAuditTemplates返回的SceneInfos下BizInfos里面的对应的StrategyType为&quot;Text&quot;的BizType值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTextBizType")]
        public string AudioTextBizType{ get; set; }

        /// <summary>
        /// <p>模板创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>模板修改时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>展示模式，取值 1:延时稳态展示; 3.实时动态展示。默认1 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayMode")]
        public long? DisplayMode{ get; set; }

        /// <summary>
        /// <p>字幕延迟展示时间,单位毫秒。默认10000。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayDelayTime")]
        public long? DisplayDelayTime{ get; set; }

        /// <summary>
        /// <p>仅当擦除类型选择了违规音频，该项可见</p><p>枚举值：</p><ul><li>blur face： 人脸模糊</li><li>blur license plate： 车牌模糊</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivacyProtection")]
        public string PrivacyProtection{ get; set; }

        /// <summary>
        /// <p>仅当擦除类型选择了“隐私保护”后，该项可见</p><p>枚举值：</p><ul><li>0： 静音</li><li>1： 哔音</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioErasureMode")]
        public ulong? AudioErasureMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "AuditConfId", this.AuditConfId);
            this.SetParamSimple(map, prefix + "ImageBizType", this.ImageBizType);
            this.SetParamSimple(map, prefix + "AudioBizType", this.AudioBizType);
            this.SetParamSimple(map, prefix + "AudioTextBizType", this.AudioTextBizType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "DisplayMode", this.DisplayMode);
            this.SetParamSimple(map, prefix + "DisplayDelayTime", this.DisplayDelayTime);
            this.SetParamSimple(map, prefix + "PrivacyProtection", this.PrivacyProtection);
            this.SetParamSimple(map, prefix + "AudioErasureMode", this.AudioErasureMode);
        }
    }
}

