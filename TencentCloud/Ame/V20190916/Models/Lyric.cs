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

    public class Lyric : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 歌词cdn地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// 歌词后缀名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileNameExt")]
        public string FileNameExt{ get; set; }

        /// <summary>
        /// 歌词类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubItemType")]
        public string SubItemType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "FileNameExt", this.FileNameExt);
            this.SetParamSimple(map, prefix + "SubItemType", this.SubItemType);
        }
    }
}

