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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeUsersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 如果IdSet不为空，则忽略其他参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdSet")]
        public ulong?[] IdSet{ get; set; }

        /// <summary>
        /// 模糊查询，IdSet、UserName、Phone为空时才生效，对用户名和姓名进行模糊查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 分页偏移位置，默认值为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 每页条目数量，默认20, 最大500
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 精确查询，IdSet为空时才生效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// 精确查询，IdSet、UserName为空时才生效。
        /// 大陆手机号直接填写，如果是其他国家、地区号码,按照"国家地区代码|手机号"的格式输入。如: "+852|xxxxxxxx"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// 邮箱，精确查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// 查询具有指定资产ID访问权限的用户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedDeviceIdSet")]
        public ulong?[] AuthorizedDeviceIdSet{ get; set; }

        /// <summary>
        /// 查询具有指定应用资产ID访问权限的用户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedAppAssetIdSet")]
        public ulong?[] AuthorizedAppAssetIdSet{ get; set; }

        /// <summary>
        /// 认证方式，0 - 本地, 1 - LDAP, 2 - OAuth, 3-ioa 不传为全部
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthTypeSet")]
        public ulong?[] AuthTypeSet{ get; set; }

        /// <summary>
        /// 部门ID，用于过滤属于某个部门的用户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DepartmentId")]
        public string DepartmentId{ get; set; }

        /// <summary>
        /// 参数过滤数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 是否获取cam用户, 0-否，1-是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCamUser")]
        public ulong? IsCamUser{ get; set; }

        /// <summary>
        /// 用户来源，0-bh，1-ioa,不传为全部
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserFromSet")]
        public ulong?[] UserFromSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "IdSet.", this.IdSet);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamArraySimple(map, prefix + "AuthorizedDeviceIdSet.", this.AuthorizedDeviceIdSet);
            this.SetParamArraySimple(map, prefix + "AuthorizedAppAssetIdSet.", this.AuthorizedAppAssetIdSet);
            this.SetParamArraySimple(map, prefix + "AuthTypeSet.", this.AuthTypeSet);
            this.SetParamSimple(map, prefix + "DepartmentId", this.DepartmentId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "IsCamUser", this.IsCamUser);
            this.SetParamArraySimple(map, prefix + "UserFromSet.", this.UserFromSet);
        }
    }
}

