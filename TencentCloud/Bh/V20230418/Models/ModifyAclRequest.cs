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

    public class ModifyAclRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>访问权限名称，最大32字符，不能包含空白字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>是否开启磁盘映射</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowDiskRedirect")]
        public bool? AllowDiskRedirect{ get; set; }

        /// <summary>
        /// <p>是否允许任意账号登录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowAnyAccount")]
        public bool? AllowAnyAccount{ get; set; }

        /// <summary>
        /// <p>访问权限ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文件上行，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipFileUp")]
        public bool? AllowClipFileUp{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文件下行，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipFileDown")]
        public bool? AllowClipFileDown{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文本（含图片）上行，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipTextUp")]
        public bool? AllowClipTextUp{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文本（含图片）下行，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipTextDown")]
        public bool? AllowClipTextDown{ get; set; }

        /// <summary>
        /// <p>是否开启文件传输上传，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowFileUp")]
        public bool? AllowFileUp{ get; set; }

        /// <summary>
        /// <p>文件传输上传大小限制（预留参数，目前暂未使用），不传时默认为0</p><p>单位：Byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFileUpSize")]
        public ulong? MaxFileUpSize{ get; set; }

        /// <summary>
        /// <p>是否开启文件传输下载，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowFileDown")]
        public bool? AllowFileDown{ get; set; }

        /// <summary>
        /// <p>文件传输下载大小限制（预留参数，目前暂未使用），不传时默认为0</p><p>单位：Byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFileDownSize")]
        public ulong? MaxFileDownSize{ get; set; }

        /// <summary>
        /// <p>关联的用户ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserIdSet")]
        public ulong?[] UserIdSet{ get; set; }

        /// <summary>
        /// <p>关联的用户组ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroupIdSet")]
        public ulong?[] UserGroupIdSet{ get; set; }

        /// <summary>
        /// <p>关联的资产ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceIdSet")]
        public ulong?[] DeviceIdSet{ get; set; }

        /// <summary>
        /// <p>关联的应用资产ID集合，不传时表示不选择任何应用资产</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppAssetIdSet")]
        public ulong?[] AppAssetIdSet{ get; set; }

        /// <summary>
        /// <p>关联的资产组ID，不传时表示不选择任何资产组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceGroupIdSet")]
        public ulong?[] DeviceGroupIdSet{ get; set; }

        /// <summary>
        /// <p>关联的资产账号，不传时表示不选择任何资产账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountSet")]
        public string[] AccountSet{ get; set; }

        /// <summary>
        /// <p>关联的高危命令模板ID，不传时表示不选择任何模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdTemplateIdSet")]
        public ulong?[] CmdTemplateIdSet{ get; set; }

        /// <summary>
        /// <p>关联高危DB模板ID，不传时表示不选择任何模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACTemplateIdSet")]
        public string[] ACTemplateIdSet{ get; set; }

        /// <summary>
        /// <p>是否开启 RDP 磁盘映射文件上传，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowDiskFileUp")]
        public bool? AllowDiskFileUp{ get; set; }

        /// <summary>
        /// <p>是否开启 RDP 磁盘映射文件下载，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowDiskFileDown")]
        public bool? AllowDiskFileDown{ get; set; }

        /// <summary>
        /// <p>是否开启rz sz文件上传，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowShellFileUp")]
        public bool? AllowShellFileUp{ get; set; }

        /// <summary>
        /// <p>是否开启rz sz文件下载，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowShellFileDown")]
        public bool? AllowShellFileDown{ get; set; }

        /// <summary>
        /// <p>是否开启 SFTP 文件删除，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowFileDel")]
        public bool? AllowFileDel{ get; set; }

        /// <summary>
        /// <p>访问权限生效时间，如:&quot;2021-09-22T00:00:00+00:00&quot;<br>生效、失效时间不填则访问权限长期有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidateFrom")]
        public string ValidateFrom{ get; set; }

        /// <summary>
        /// <p>访问权限失效时间，如:&quot;2021-09-23T00:00:00+00:00&quot;<br>生效、失效时间不填则访问权限长期有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidateTo")]
        public string ValidateTo{ get; set; }

        /// <summary>
        /// <p>权限所属部门的ID，如：1.2.3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DepartmentId")]
        public string DepartmentId{ get; set; }

        /// <summary>
        /// <p>是否允许使用访问串，不传时默认为true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowAccessCredential")]
        public bool? AllowAccessCredential{ get; set; }

        /// <summary>
        /// <p>是否允许键盘记录，不传时默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowKeyboardLogger")]
        public bool? AllowKeyboardLogger{ get; set; }

        /// <summary>
        /// <p>访问串有效期最大时长，秒数，允许使用访问串时需大于0且必须为86400整数倍，不传时默认为9999天对应的秒数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAccessCredentialDuration")]
        public ulong? MaxAccessCredentialDuration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "AllowDiskRedirect", this.AllowDiskRedirect);
            this.SetParamSimple(map, prefix + "AllowAnyAccount", this.AllowAnyAccount);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "AllowClipFileUp", this.AllowClipFileUp);
            this.SetParamSimple(map, prefix + "AllowClipFileDown", this.AllowClipFileDown);
            this.SetParamSimple(map, prefix + "AllowClipTextUp", this.AllowClipTextUp);
            this.SetParamSimple(map, prefix + "AllowClipTextDown", this.AllowClipTextDown);
            this.SetParamSimple(map, prefix + "AllowFileUp", this.AllowFileUp);
            this.SetParamSimple(map, prefix + "MaxFileUpSize", this.MaxFileUpSize);
            this.SetParamSimple(map, prefix + "AllowFileDown", this.AllowFileDown);
            this.SetParamSimple(map, prefix + "MaxFileDownSize", this.MaxFileDownSize);
            this.SetParamArraySimple(map, prefix + "UserIdSet.", this.UserIdSet);
            this.SetParamArraySimple(map, prefix + "UserGroupIdSet.", this.UserGroupIdSet);
            this.SetParamArraySimple(map, prefix + "DeviceIdSet.", this.DeviceIdSet);
            this.SetParamArraySimple(map, prefix + "AppAssetIdSet.", this.AppAssetIdSet);
            this.SetParamArraySimple(map, prefix + "DeviceGroupIdSet.", this.DeviceGroupIdSet);
            this.SetParamArraySimple(map, prefix + "AccountSet.", this.AccountSet);
            this.SetParamArraySimple(map, prefix + "CmdTemplateIdSet.", this.CmdTemplateIdSet);
            this.SetParamArraySimple(map, prefix + "ACTemplateIdSet.", this.ACTemplateIdSet);
            this.SetParamSimple(map, prefix + "AllowDiskFileUp", this.AllowDiskFileUp);
            this.SetParamSimple(map, prefix + "AllowDiskFileDown", this.AllowDiskFileDown);
            this.SetParamSimple(map, prefix + "AllowShellFileUp", this.AllowShellFileUp);
            this.SetParamSimple(map, prefix + "AllowShellFileDown", this.AllowShellFileDown);
            this.SetParamSimple(map, prefix + "AllowFileDel", this.AllowFileDel);
            this.SetParamSimple(map, prefix + "ValidateFrom", this.ValidateFrom);
            this.SetParamSimple(map, prefix + "ValidateTo", this.ValidateTo);
            this.SetParamSimple(map, prefix + "DepartmentId", this.DepartmentId);
            this.SetParamSimple(map, prefix + "AllowAccessCredential", this.AllowAccessCredential);
            this.SetParamSimple(map, prefix + "AllowKeyboardLogger", this.AllowKeyboardLogger);
            this.SetParamSimple(map, prefix + "MaxAccessCredentialDuration", this.MaxAccessCredentialDuration);
        }
    }
}

