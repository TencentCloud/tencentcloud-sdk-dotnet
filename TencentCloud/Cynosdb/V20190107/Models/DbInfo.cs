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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class DbInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// 字符集类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CharacterSet")]
        public string CharacterSet{ get; set; }

        /// <summary>
        /// 数据库状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 排序规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollateRule")]
        public string CollateRule{ get; set; }

        /// <summary>
        /// 数据库备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 用户权限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserHostPrivileges")]
        public UserHostPrivilege[] UserHostPrivileges{ get; set; }

        /// <summary>
        /// 数据库ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbId")]
        public long? DbId{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 用户appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// 用户Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 集群Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamSimple(map, prefix + "CharacterSet", this.CharacterSet);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CollateRule", this.CollateRule);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "UserHostPrivileges.", this.UserHostPrivileges);
            this.SetParamSimple(map, prefix + "DbId", this.DbId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
        }
    }
}

