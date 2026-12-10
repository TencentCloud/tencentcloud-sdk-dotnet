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

    public class VideoMaterial : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 素材元信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaData")]
        public MediaMetaData MetaData{ get; set; }

        /// <summary>
        /// 雪碧图信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageSpriteInfo")]
        public MediaImageSpriteInfo ImageSpriteInfo{ get; set; }

        /// <summary>
        /// 素材媒体文件的播放 URL 地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialUrl")]
        public string MaterialUrl{ get; set; }

        /// <summary>
        /// 素材媒体文件的封面图片地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverUrl")]
        public string CoverUrl{ get; set; }

        /// <summary>
        /// 媒体文件分辨率。取值为：LD/SD/HD/FHD/2K/4K。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// 素材状态。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialStatus")]
        public MaterialStatus MaterialStatus{ get; set; }

        /// <summary>
        /// 素材媒体文件的原始 URL 地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalUrl")]
        public string OriginalUrl{ get; set; }

        /// <summary>
        /// 云点播媒资 FileId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodFileId")]
        public string VodFileId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "MetaData.", this.MetaData);
            this.SetParamObj(map, prefix + "ImageSpriteInfo.", this.ImageSpriteInfo);
            this.SetParamSimple(map, prefix + "MaterialUrl", this.MaterialUrl);
            this.SetParamSimple(map, prefix + "CoverUrl", this.CoverUrl);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamObj(map, prefix + "MaterialStatus.", this.MaterialStatus);
            this.SetParamSimple(map, prefix + "OriginalUrl", this.OriginalUrl);
            this.SetParamSimple(map, prefix + "VodFileId", this.VodFileId);
        }
    }
}

