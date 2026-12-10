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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class DataDisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 云盘类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// 文件系统(ext3/ext4/xfs)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystem")]
        public string FileSystem{ get; set; }

        /// <summary>
        /// 云盘大小(G）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// 是否自动化格式盘并挂载
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoFormatAndMount")]
        public bool? AutoFormatAndMount{ get; set; }

        /// <summary>
        /// 挂载目录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountTarget")]
        public string MountTarget{ get; set; }

        /// <summary>
        /// 挂载设备名或分区名，当且仅当添加已有节点时需要
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskPartition")]
        public string DiskPartition{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "FileSystem", this.FileSystem);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "AutoFormatAndMount", this.AutoFormatAndMount);
            this.SetParamSimple(map, prefix + "MountTarget", this.MountTarget);
            this.SetParamSimple(map, prefix + "DiskPartition", this.DiskPartition);
        }
    }
}

