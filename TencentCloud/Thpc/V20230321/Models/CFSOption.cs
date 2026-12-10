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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class CFSOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件系统本地挂载路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalPath")]
        public string LocalPath{ get; set; }

        /// <summary>
        /// 文件系统远程挂载ip及路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemotePath")]
        public string RemotePath{ get; set; }

        /// <summary>
        /// 文件系统协议类型。
        /// <li>NFS 3.0</li>
        /// <li>NFS 4.0</li>
        /// <li>TURBO</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 文件系统存储类型，默认值SD；其中 SD 为通用标准型标准型存储， HP为通用性能型存储， TB为turbo标准型， TP 为turbo性能型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// 文件系统挂载挂载命令参数选项。
        /// - NFS 3.0默认值：vers=3,nolock,proto=tcp,noresvport
        /// - NFS 4.0默认值：vers=4.0,noresvport
        /// - TURBO默认值：user_xattr
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountOption")]
        public string MountOption{ get; set; }

        /// <summary>
        /// 文件系统ID    文件系统ID通过调用接口[DescribeCfsFileSystems](https://cloud.tencent.com/document/product/582/38170)获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LocalPath", this.LocalPath);
            this.SetParamSimple(map, prefix + "RemotePath", this.RemotePath);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "MountOption", this.MountOption);
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
        }
    }
}

