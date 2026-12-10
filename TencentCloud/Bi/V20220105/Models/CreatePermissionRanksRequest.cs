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

namespace TencentCloud.Bi.V20220105.Models
{
    using System.Collections.Generic;

    public class CreatePermissionRanksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>页数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableId")]
        public long? TableId{ get; set; }

        /// <summary>
        /// <p>模式</p><p>枚举值：</p><ul><li>ALL： 全部</li><li>Specify： 指定</li><li>TAG： 标签</li></ul><p>默认值：ALL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>角色类型</p><p>枚举值：</p><ul><li>ROLES： 按角色</li><li>Others： 其它</li></ul><p>默认值：Others</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleType")]
        public string RoleType{ get; set; }

        /// <summary>
        /// <p>所有页码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleId")]
        public long? RoleId{ get; set; }

        /// <summary>
        /// <p>规则信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RulerInfo")]
        public string RulerInfo{ get; set; }

        /// <summary>
        /// <p>类型</p><p>枚举值：</p><ul><li>ROW： 行权限</li><li>COLUMN： 列权限</li></ul><p>默认值：ROW</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>开启状态</p><p>枚举值：</p><ul><li>Open： 开启</li><li>Close： 关闭</li></ul><p>默认值：Close</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenStatus")]
        public string OpenStatus{ get; set; }

        /// <summary>
        /// <p>项目id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// <p>行列权限配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowColumnConfigList")]
        public RowColumnConfig[] RowColumnConfigList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableId", this.TableId);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "RoleType", this.RoleType);
            this.SetParamSimple(map, prefix + "RoleId", this.RoleId);
            this.SetParamSimple(map, prefix + "RulerInfo", this.RulerInfo);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "OpenStatus", this.OpenStatus);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamArrayObj(map, prefix + "RowColumnConfigList.", this.RowColumnConfigList);
        }
    }
}

