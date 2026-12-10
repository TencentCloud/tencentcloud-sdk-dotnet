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

namespace TencentCloud.Ame.V20190916.Models
{
    using System.Collections.Generic;

    public class KTVMusicBaseInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 歌曲 Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MusicId")]
        public string MusicId{ get; set; }

        /// <summary>
        /// 歌曲名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 演唱者基础信息列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SingerInfoSet")]
        public KTVSingerBaseInfo[] SingerInfoSet{ get; set; }

        /// <summary>
        /// 已弃用，请使用SingerInfoSet
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SingerSet")]
        public string[] SingerSet{ get; set; }

        /// <summary>
        /// 作词者列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LyricistSet")]
        public string[] LyricistSet{ get; set; }

        /// <summary>
        /// 作曲者列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComposerSet")]
        public string[] ComposerSet{ get; set; }

        /// <summary>
        /// 标签列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public string[] TagSet{ get; set; }

        /// <summary>
        /// 歌曲时长
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public ulong? Duration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MusicId", this.MusicId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "SingerInfoSet.", this.SingerInfoSet);
            this.SetParamArraySimple(map, prefix + "SingerSet.", this.SingerSet);
            this.SetParamArraySimple(map, prefix + "LyricistSet.", this.LyricistSet);
            this.SetParamArraySimple(map, prefix + "ComposerSet.", this.ComposerSet);
            this.SetParamArraySimple(map, prefix + "TagSet.", this.TagSet);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
        }
    }
}

