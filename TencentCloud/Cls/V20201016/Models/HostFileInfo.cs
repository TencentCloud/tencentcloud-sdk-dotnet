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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class HostFileInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 日志文件夹
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogPath")]
        public string LogPath{ get; set; }

        /// <summary>
        /// 日志文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePattern")]
        public string FilePattern{ get; set; }

        /// <summary>
        /// metadata信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomLabels")]
        public string[] CustomLabels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LogPath", this.LogPath);
            this.SetParamSimple(map, prefix + "FilePattern", this.FilePattern);
            this.SetParamArraySimple(map, prefix + "CustomLabels.", this.CustomLabels);
        }
    }
}

