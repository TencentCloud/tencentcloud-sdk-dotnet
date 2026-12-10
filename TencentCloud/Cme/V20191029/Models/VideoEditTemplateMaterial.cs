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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class VideoEditTemplateMaterial : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 视频编辑模板宽高比。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AspectRatio")]
        public string AspectRatio{ get; set; }

        /// <summary>
        /// 卡槽信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlotSet")]
        public SlotInfo[] SlotSet{ get; set; }

        /// <summary>
        /// 模板预览视频 URL 地址 。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewVideoUrl")]
        public string PreviewVideoUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AspectRatio", this.AspectRatio);
            this.SetParamArrayObj(map, prefix + "SlotSet.", this.SlotSet);
            this.SetParamSimple(map, prefix + "PreviewVideoUrl", this.PreviewVideoUrl);
        }
    }
}

