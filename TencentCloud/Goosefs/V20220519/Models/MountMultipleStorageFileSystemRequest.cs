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

namespace TencentCloud.Goosefs.V20220519.Models
{
    using System.Collections.Generic;

    public class MountMultipleStorageFileSystemRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户端集群所属的文件系统id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// 客户端集群Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerClusterId")]
        public string CustomerClusterId{ get; set; }

        /// <summary>
        /// 挂载的存储集群的id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageFileSystemId")]
        public string StorageFileSystemId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "CustomerClusterId", this.CustomerClusterId);
            this.SetParamSimple(map, prefix + "StorageFileSystemId", this.StorageFileSystemId);
        }
    }
}

