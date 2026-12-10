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

namespace TencentCloud.Bm.V20180423.Models
{
    using System.Collections.Generic;

    public class OsInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 操作系统ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsTypeId")]
        public ulong? OsTypeId{ get; set; }

        /// <summary>
        /// 操作系统名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsName")]
        public string OsName{ get; set; }

        /// <summary>
        /// 操作系统名称描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsDescription")]
        public string OsDescription{ get; set; }

        /// <summary>
        /// 操作系统英文名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsEnglishDescription")]
        public string OsEnglishDescription{ get; set; }

        /// <summary>
        /// 操作系统的分类，如CentOs Debian
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsClass")]
        public string OsClass{ get; set; }

        /// <summary>
        /// 标识镜像分类。public:公共镜像; private: 专属镜像
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageTag")]
        public string ImageTag{ get; set; }

        /// <summary>
        /// 操作系统，ext4文件下所支持的最大的磁盘大小。单位为T
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxPartitionSize")]
        public ulong? MaxPartitionSize{ get; set; }

        /// <summary>
        /// 黑石版本号
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsMinorVersion")]
        public string OsMinorVersion{ get; set; }

        /// <summary>
        /// 黑石版本
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsMinorClass")]
        public string OsMinorClass{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OsTypeId", this.OsTypeId);
            this.SetParamSimple(map, prefix + "OsName", this.OsName);
            this.SetParamSimple(map, prefix + "OsDescription", this.OsDescription);
            this.SetParamSimple(map, prefix + "OsEnglishDescription", this.OsEnglishDescription);
            this.SetParamSimple(map, prefix + "OsClass", this.OsClass);
            this.SetParamSimple(map, prefix + "ImageTag", this.ImageTag);
            this.SetParamSimple(map, prefix + "MaxPartitionSize", this.MaxPartitionSize);
            this.SetParamSimple(map, prefix + "OsMinorVersion", this.OsMinorVersion);
            this.SetParamSimple(map, prefix + "OsMinorClass", this.OsMinorClass);
        }
    }
}

