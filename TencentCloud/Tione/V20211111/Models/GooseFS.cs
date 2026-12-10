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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class GooseFS : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>goosefs实例id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>GooseFS类型，包括GooseFS和GooseFSx</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>GooseFSx实例需要挂载的路径</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>GooseFS命名空间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameSpace")]
        public string NameSpace{ get; set; }

        /// <summary>
        /// <p>客户端的挂载参数，逗号分隔的参数名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountOptions")]
        public string MountOptions{ get; set; }

        /// <summary>
        /// <p>GooseFS FUSE，支持用户自定义配置，输入格式为“空格”分隔的参数名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuseOptions")]
        public string FuseOptions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "NameSpace", this.NameSpace);
            this.SetParamSimple(map, prefix + "MountOptions", this.MountOptions);
            this.SetParamSimple(map, prefix + "FuseOptions", this.FuseOptions);
        }
    }
}

