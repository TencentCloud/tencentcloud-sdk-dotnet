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

    public class CloudEffectTemplateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>特效模板ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>特效模板名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>模板预览URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoUrl")]
        public string VideoUrl{ get; set; }

        /// <summary>
        /// <p>模板封面图片URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverImageUrl")]
        public string CoverImageUrl{ get; set; }

        /// <summary>
        /// <p>模板视频宽高比。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoRatio")]
        public string VideoRatio{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "VideoUrl", this.VideoUrl);
            this.SetParamSimple(map, prefix + "CoverImageUrl", this.CoverImageUrl);
            this.SetParamSimple(map, prefix + "VideoRatio", this.VideoRatio);
        }
    }
}

