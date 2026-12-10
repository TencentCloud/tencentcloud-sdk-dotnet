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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class DescribeLocalAccountsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 管理域实例ID，用于CAM管理域权限分配。若企业未进行管理域的划分，可直接传入根域"1"，此时表示针对当前企业的全部设备和账号进行接口CRUD，具体CRUD的影响范围限制于相应接口的入参。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainInstanceId")]
        public string DomainInstanceId{ get; set; }

        /// <summary>
        /// 查询条件：过滤或排序
        /// 1、UserName，string类型，姓名
        /// 是否必填：否
        /// 过滤支持：是，支持eq、like、ilike
        /// 排序支持：否
        /// 2、UserId，string类型，账户
        /// 是否必填：否
        /// 过滤支持：是，支持eq、like、ilike
        /// 排序支持：否
        /// 3、Phone，string类型，手机号
        /// 是否必填：否
        /// 过滤支持：是，支持eq、like、ilike
        /// 排序支持：否
        /// 4、Email，string类型，邮箱
        /// 是否必填：否
        /// 过滤支持：是，支持eq、like、ilike
        /// 排序支持：否
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Condition")]
        public Condition Condition{ get; set; }

        /// <summary>
        /// 获取账号的分组ID，不传默认获取全网根账号组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountGroupId")]
        public long? AccountGroupId{ get; set; }

        /// <summary>
        /// 是否仅展示当前目录下用户 1： 递归显示 2：仅显示当前目录下用户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowFlag")]
        public long? ShowFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DomainInstanceId", this.DomainInstanceId);
            this.SetParamObj(map, prefix + "Condition.", this.Condition);
            this.SetParamSimple(map, prefix + "AccountGroupId", this.AccountGroupId);
            this.SetParamSimple(map, prefix + "ShowFlag", this.ShowFlag);
        }
    }
}

