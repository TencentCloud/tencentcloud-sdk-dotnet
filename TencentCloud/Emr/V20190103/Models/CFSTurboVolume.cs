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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class CFSTurboVolume : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存储卷名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeName")]
        public string VolumeName{ get; set; }

        /// <summary>
        /// <p>文件系统 id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// <p>CFSId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FSId")]
        public string FSId{ get; set; }

        /// <summary>
        /// <p>挂载点 ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// <p>cfs子目录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubPath")]
        public string SubPath{ get; set; }

        /// <summary>
        /// <p>lustre挂载根目录，默认为/cfs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RootDir")]
        public string RootDir{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeName", this.VolumeName);
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "FSId", this.FSId);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "SubPath", this.SubPath);
            this.SetParamSimple(map, prefix + "RootDir", this.RootDir);
        }
    }
}

