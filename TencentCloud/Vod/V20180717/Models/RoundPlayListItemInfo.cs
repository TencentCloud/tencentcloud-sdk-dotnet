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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class RoundPlayListItemInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>媒体文件标识。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// <p>播放的音视频类型，Type 对应的格式必须为 HLS 格式。</p><p>枚举值：</p><ul><li>Transcode： 转码输出；转码输出会有多个模版，必须指定 Definition。 字段</li><li>Original： 原始音视频。</li><li>JustInTimeTranscode： 即时转码。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioVideoType")]
        public string AudioVideoType{ get; set; }

        /// <summary>
        /// <p>播放节目的 ID，由系统分配。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemId")]
        public string ItemId{ get; set; }

        /// <summary>
        /// <p>指定播放的转码模板，当 AudioVideoType 为 Transcode 时必须指定。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "AudioVideoType", this.AudioVideoType);
            this.SetParamSimple(map, prefix + "ItemId", this.ItemId);
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
        }
    }
}

