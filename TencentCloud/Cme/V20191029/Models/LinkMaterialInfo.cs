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

    public class LinkMaterialInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 素材基本信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicInfo")]
        public MaterialBasicInfo BasicInfo{ get; set; }

        /// <summary>
        /// 视频素材信息。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoMaterial")]
        public VideoMaterial VideoMaterial{ get; set; }

        /// <summary>
        /// 音频素材信息。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioMaterial")]
        public AudioMaterial AudioMaterial{ get; set; }

        /// <summary>
        /// 图片素材信息。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageMaterial")]
        public ImageMaterial ImageMaterial{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "BasicInfo.", this.BasicInfo);
            this.SetParamObj(map, prefix + "VideoMaterial.", this.VideoMaterial);
            this.SetParamObj(map, prefix + "AudioMaterial.", this.AudioMaterial);
            this.SetParamObj(map, prefix + "ImageMaterial.", this.ImageMaterial);
        }
    }
}

